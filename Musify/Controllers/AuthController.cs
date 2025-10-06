using Application.Interfaces;
using Domain.Entities;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Musify.DTOs.Security;
using Musify.DTOs.UserDTOs;
using Musify.Helpers;
using Musify.Mapping;
using Musify.Options;
using System.ComponentModel.DataAnnotations;

namespace Musify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Users ")]
    [ApiConventionType(typeof(DefaultApiConventions))]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly GoogleAuthOptions _googleAuthOptions;

        public AuthController(IUserService userService, JwtTokenGenerator jwtTokenGenerator, IOptions<GoogleAuthOptions> googleAuthOptions)
        {
            _userService = userService;
            _jwtTokenGenerator = jwtTokenGenerator;
            _googleAuthOptions = googleAuthOptions.Value;
        }

        private IActionResult? ValidateUserForLogin(Users? user, string password)
        {
            if (user == null)
                return Unauthorized(new { message = "Invalid email or password" });

            if (user.IsDeleted)
                return Unauthorized(new
                {
                    message = "This account has been deleted. Please contact support or create a new account with a different email address"
                });

            if (!user.IsActive)
                return Unauthorized(new
                {
                    message = "Your account is currently inactive. Please contact support to reactivate your account"
                });

            if (string.IsNullOrEmpty(password) || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password" });

            return null; 
        }

        private IActionResult? ValidateUserForRegister(Users? user)
        {
            if (user == null)
                return null;

            return Unauthorized(new { message = "Account already associated with this email" });
        }

        [AllowAnonymous]
        [HttpPost("register")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            var normalizedEmail = dto.Email?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(normalizedEmail))
            {
                return BadRequest(new { message = "Email address is required" });
            }

            var existingUser = await _userService.GetUserByEmailIncludeDeleted(normalizedEmail);
            var validationResult = ValidateUserForRegister(existingUser);
            if (validationResult != null)
                return validationResult;

            var user = dto.ToEntity();
            await _userService.CreateUser(user);
            return Ok(new { message = "User registered successfully." });

        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var normalizedEmail = dto.Email?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(normalizedEmail))
            {
                return BadRequest(new { message = "Email address is required" });
            }

            var user = await _userService.GetUserByEmailIncludeDeleted(normalizedEmail);
            var validationResult = ValidateUserForLogin(user, dto.Password);
            if (validationResult != null)
                return validationResult;

            var token = _jwtTokenGenerator.GenerateToken(user);

            user.Token = token;
            await _userService.UpdateUser(user);
            return Ok(new
            {
                message = "Login successful",
                token,
                user = new
                {
                    id = user.Id,
                    email = user.Email,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    isActive = user.IsActive
                }
            });
        }

        [AllowAnonymous]
        [HttpPost("google-login")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.Token))
                {
                    return BadRequest(new { message = "Google token is required" });
                }

                var payload = await GoogleJsonWebSignature.ValidateAsync(request.Token, new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new[] { _googleAuthOptions.ClientId }
                });

                var normalizedEmail = payload.Email?.Trim().ToLowerInvariant();
                if (string.IsNullOrEmpty(normalizedEmail))
                {
                    return BadRequest(new { message = "Email not provided by Google" });
                }
                var user = await ExecuteWithRetry(async () =>
                    await _userService.GetUserByEmailIncludeDeleted(normalizedEmail));

                if (user == null)
                {
                    user = new Users
                    {
                        Email = normalizedEmail,
                        FirstName = payload.GivenName ?? "",
                        LastName = payload.FamilyName ?? "",
                        Country = "Unknown",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                        Role = "user",
                        IsActive = true,
                        IsDeleted = false,
                        Token = ""
                    };

                    await ExecuteWithRetry(async () => await _userService.CreateUser(user));
                }
                else
                {
                    if (user.IsDeleted)
                    {
                        return Unauthorized(new { message = "This account has been deleted. Please contact support." });
                    }

                    if (!user.IsActive)
                    {
                        return Unauthorized(new { message = "Your account is currently inactive. Please contact support." });
                    }
                }

                var token = _jwtTokenGenerator.GenerateToken(user);
                user.Token = token;
                await ExecuteWithRetry(async () => await _userService.UpdateUser(user));

                return Ok(new
                {
                    message = "Google login successful",
                    token,
                    user = new
                    {
                        id = user.Id,
                        email = user.Email,
                        firstName = user.FirstName,
                        lastName = user.LastName,
                        isActive = user.IsActive
                    }
                });
            }
            catch (InvalidJwtException ex)
            {
                return BadRequest(new { message = "Invalid Google token", error = ex.Message });
            }
            catch (SqlException ex) when (IsTransientError(ex))
            {
                return StatusCode(503, new { message = "Database temporarily unavailable. Please try again.", error = "transient failure" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Google login error: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred during Google authentication", error = ex.Message });
            }
        }

        private async Task<T> ExecuteWithRetry<T>(Func<Task<T>> operation, int maxRetries = 3)
        {
            var delay = TimeSpan.FromMilliseconds(500);

            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    return await operation();
                }
                catch (SqlException ex) when (IsTransientError(ex) && i < maxRetries - 1)
                {
                    await Task.Delay(delay);
                    delay = TimeSpan.FromMilliseconds(delay.TotalMilliseconds * 2); // Exponential backoff
                }
            }
            return await operation();
        }

        private async Task ExecuteWithRetry(Func<Task> operation, int maxRetries = 3)
        {
            var delay = TimeSpan.FromMilliseconds(500);

            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    await operation();
                    return;
                }
                catch (SqlException ex) when (IsTransientError(ex) && i < maxRetries - 1)
                {
                    await Task.Delay(delay);
                    delay = TimeSpan.FromMilliseconds(delay.TotalMilliseconds * 2);
                }
            }
            await operation();
        }

        private static bool IsTransientError(SqlException ex)
        {
            var transientErrors = new[] { 2, 20, 64, 233, 10053, 10054, 10060, 40197, 40501, 40613, 49918, 49919, 49920 };
            return transientErrors.Contains(ex.Number);
        }


        [AllowAnonymous]
        [HttpPost("forgot-password")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var token = await _userService.GeneratePasswordResetToken(dto.Email);
            if (token == null)
                return NotFound("User not found");

            // simulate email sending
            return Ok(new { Message = "Password reset token generated", Token = token });
        }

        [AllowAnonymous]
        [HttpPost("reset-password")]    
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var success = await _userService.ResetPassword(dto.Token, dto.NewPassword);
            return success ? Ok(new { message = "Password reset successful" }) : BadRequest(new { message = "Invalid token or password." });
        }
    }
}
