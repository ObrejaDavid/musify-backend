using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Musify.DTOs.Security;
using Musify.DTOs.UserDTOs;
using Musify.Helpers;
using Musify.Mapping;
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

        public AuthController(IUserService userService, JwtTokenGenerator jwtTokenGenerator)
        {
            _userService = userService;
            _jwtTokenGenerator = jwtTokenGenerator;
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
