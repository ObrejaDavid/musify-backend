using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Musify.DTOs.AccessibilityDTOs;
using Musify.Mapping;
using System.Security.Claims;

namespace Musify.Controllers;

/// <summary>
/// Controller for accessibility features
/// Implements WCAG 2.1 Level AA compliance
/// Provides endpoints for Text-to-Speech, visual accessibility, and screen reader optimization
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AccessibilityController : ControllerBase
{
    private readonly IAccessibilityService _accessibilityService;
    private readonly ILogger<AccessibilityController> _logger;

    public AccessibilityController(
        IAccessibilityService accessibilityService,
        ILogger<AccessibilityController> logger)
    {
        _accessibilityService = accessibilityService;
        _logger = logger;
    }

    /// <summary>
    /// Get accessibility settings for the authenticated user
    /// </summary>
    /// <returns>User's accessibility settings</returns>
    /// <response code="200">Returns the user's accessibility settings</response>
    /// <response code="404">If settings not found</response>
    [HttpGet("settings")]
    [Authorize]
    [ProducesResponseType(typeof(AccessibilitySettingsResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSettings()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        
        var settings = await _accessibilityService.GetUserSettingsAsync(userId);
        
        if (settings == null)
        {
            return NotFound(new { message = "Accessibility settings not found. Default settings will be used." });
        }

        return Ok(settings.ToResponseDTO());
    }

    /// <summary>
    /// Create or update accessibility settings for the authenticated user
    /// </summary>
    /// <param name="request">Accessibility settings to apply</param>
    /// <returns>Updated accessibility settings</returns>
    /// <response code="200">Settings successfully updated</response>
    /// <response code="400">Invalid settings provided</response>
    [HttpPut("settings")]
    [Authorize]
    [ProducesResponseType(typeof(AccessibilitySettingsResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSettings([FromBody] AccessibilitySettingsRequestDTO request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        // Get existing settings or create new
        var existingSettings = await _accessibilityService.GetUserSettingsAsync(userId);
        
        if (existingSettings != null)
        {
            existingSettings.UpdateFromDTO(request);
            var updated = await _accessibilityService.CreateOrUpdateSettingsAsync(userId, existingSettings);
            return Ok(updated.ToResponseDTO());
        }
        else
        {
            var newSettings = request.ToEntity(userId);
            var created = await _accessibilityService.CreateOrUpdateSettingsAsync(userId, newSettings);
            return Ok(created.ToResponseDTO());
        }
    }

    /// <summary>
    /// Delete accessibility settings for the authenticated user (reset to defaults)
    /// </summary>
    /// <response code="204">Settings successfully deleted</response>
    /// <response code="404">Settings not found</response>
    [HttpDelete("settings")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSettings()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        
        var deleted = await _accessibilityService.DeleteUserSettingsAsync(userId);
        
        if (!deleted)
        {
            return NotFound(new { message = "Accessibility settings not found" });
        }

        return NoContent();
    }

    /// <summary>
    /// Convert text to speech using Windows Speech API (SAPI)
    /// Integrates with Windows Narrator and system accessibility settings
    /// Returns audio in WAV format
    /// </summary>
    /// <param name="request">Text to convert and speech parameters</param>
    /// <returns>Audio file in WAV format</returns>
    /// <response code="200">Returns audio file</response>
    /// <response code="400">Invalid request</response>
    [HttpPost("text-to-speech")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TextToSpeech([FromBody] TextToSpeechRequestDTO request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new { message = "Text is required" });
        }

        try
        {
            var audioBytes = await _accessibilityService.ConvertTextToSpeechAsync(
                request.Text,
                request.Voice,
                request.Rate,
                request.Volume
            );

            return File(audioBytes, "audio/wav", "speech.wav");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting text to speech");
            return StatusCode(500, new { message = "Error generating speech", error = ex.Message });
        }
    }

    /// <summary>
    /// Get available voices for text-to-speech
    /// Lists all Windows Speech API (SAPI) voices installed on the system
    /// </summary>
    /// <returns>List of available voice names</returns>
    /// <response code="200">Returns list of voices</response>
    [HttpGet("voices")]
    [ProducesResponseType(typeof(string[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAvailableVoices()
    {
        try
        {
            var voices = await _accessibilityService.GetAvailableVoicesAsync();
            return Ok(new { voices, count = voices.Length });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available voices");
            return StatusCode(500, new { message = "Error retrieving voices", error = ex.Message });
        }
    }

    /// <summary>
    /// Generate ARIA labels for content to improve screen reader accessibility
    /// Follows WAI-ARIA 1.2 specification
    /// </summary>
    /// <param name="content">Content to generate labels for</param>
    /// <param name="contentType">Type of content (song, playlist, album, button, navigation)</param>
    /// <returns>ARIA attributes dictionary</returns>
    /// <response code="200">Returns ARIA attributes</response>
    /// <response code="400">Invalid request</response>
    [HttpGet("aria-labels")]
    [ProducesResponseType(typeof(Dictionary<string, string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateAriaLabels(
        [FromQuery] string content,
        [FromQuery] string contentType)
    {
        if (string.IsNullOrWhiteSpace(content) || string.IsNullOrWhiteSpace(contentType))
        {
            return BadRequest(new { message = "Content and contentType are required" });
        }

        try
        {
            var ariaAttributes = await _accessibilityService.GenerateAriaLabelsAsync(content, contentType);
            return Ok(new { content, contentType, ariaAttributes });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating ARIA labels");
            return StatusCode(500, new { message = "Error generating ARIA labels", error = ex.Message });
        }
    }

    /// <summary>
    /// Health check endpoint with accessibility metadata
    /// </summary>
    /// <returns>Service status and accessibility API information</returns>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            service = "Musify Accessibility API",
            wcagCompliance = "WCAG 2.1 Level AA",
            features = new[]
            {
                "Text-to-Speech (Windows SAPI)",
                "Screen Reader Optimization",
                "High Contrast Mode",
                "Keyboard Navigation",
                "ARIA Labels Generation",
                "Visual Accessibility Settings"
            },
            supportedScreenReaders = new[]
            {
                "Windows Narrator",
                "NVDA",
                "JAWS",
                "Any SAPI-compatible screen reader"
            }
        });
    }
}
