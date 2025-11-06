using Application.Contracts;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using System.Speech.Synthesis;
using System.Text;

namespace Application.UseCases;

/// <summary>
/// Service implementation for accessibility features
/// Uses System.Speech API for Windows accessibility integration
/// Compliant with WCAG 2.1 Level AA guidelines
/// </summary>
public class AccessibilityService : IAccessibilityService
{
    private readonly IAccessibilityRepository _repository;

    public AccessibilityService(IAccessibilityRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserAccessibilitySettings?> GetUserSettingsAsync(int userId)
    {
        return await _repository.GetByUserIdAsync(userId);
    }

    public async Task<UserAccessibilitySettings> CreateOrUpdateSettingsAsync(int userId, UserAccessibilitySettings settings)
    {
        if (!await ValidateAccessibilitySettingsAsync(settings))
        {
            throw new BusinessException("Invalid accessibility settings");
        }

        settings.UserId = userId;
        settings.UpdatedAt = DateTime.UtcNow;

        var existing = await _repository.GetByUserIdAsync(userId);
        
        if (existing != null)
        {
            settings.Id = existing.Id;
            settings.CreatedAt = existing.CreatedAt;
            return await _repository.UpdateAsync(settings);
        }
        else
        {
            settings.CreatedAt = DateTime.UtcNow;
            return await _repository.CreateAsync(settings);
        }
    }

    public async Task<bool> DeleteUserSettingsAsync(int userId)
    {
        return await _repository.DeleteAsync(userId);
    }

    /// <summary>
    /// Converts text to speech using Windows Speech API (System.Speech)
    /// This integrates with Windows Narrator and SAPI
    /// </summary>
    public async Task<byte[]> ConvertTextToSpeechAsync(string text, string? voice = null, int? rate = null, int? volume = null)
    {
        return await Task.Run(() =>
        {
            using var synthesizer = new SpeechSynthesizer();
            using var memoryStream = new MemoryStream();

            // Configure voice if specified
            if (!string.IsNullOrEmpty(voice) && voice != "default")
            {
                try
                {
                    synthesizer.SelectVoice(voice);
                }
                catch
                {
                    // Fall back to default voice if specified voice not found
                }
            }

            // Configure rate (50-200% -> -10 to 10 scale)
            if (rate.HasValue)
            {
                int adjustedRate = ((rate.Value - 100) * 10) / 50; // Convert percentage to -10 to 10
                synthesizer.Rate = Math.Clamp(adjustedRate, -10, 10);
            }

            // Configure volume (0-100%)
            if (volume.HasValue)
            {
                synthesizer.Volume = Math.Clamp(volume.Value, 0, 100);
            }

            // Set output to memory stream
            synthesizer.SetOutputToWaveStream(memoryStream);

            // Synthesize speech
            synthesizer.Speak(text);

            return memoryStream.ToArray();
        });
    }

    /// <summary>
    /// Gets available Windows Speech API voices
    /// These integrate with Windows accessibility settings
    /// </summary>
    public async Task<string[]> GetAvailableVoicesAsync()
    {
        return await Task.Run(() =>
        {
            using var synthesizer = new SpeechSynthesizer();
            var voices = synthesizer.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToArray();
            return voices;
        });
    }

    public async Task<bool> ValidateAccessibilitySettingsAsync(UserAccessibilitySettings settings)
    {
        return await Task.Run(() =>
        {
            // Validate speech rate (50-200%)
            if (settings.SpeechRate < 50 || settings.SpeechRate > 200)
                return false;

            // Validate speech volume (0-100%)
            if (settings.SpeechVolume < 0 || settings.SpeechVolume > 100)
                return false;

            // Validate font size (100-200%)
            if (settings.FontSize < 100 || settings.FontSize > 200)
                return false;

            // Validate color scheme
            var validSchemes = new[] { "default", "dark", "high-contrast" };
            if (!validSchemes.Contains(settings.ColorScheme?.ToLower()))
                return false;

            return true;
        });
    }

    /// <summary>
    /// Generates ARIA labels for content to improve screen reader accessibility
    /// Follows WAI-ARIA 1.2 specification
    /// </summary>
    public async Task<Dictionary<string, string>> GenerateAriaLabelsAsync(string content, string contentType)
    {
        return await Task.Run(() =>
        {
            var ariaAttributes = new Dictionary<string, string>();

            switch (contentType.ToLower())
            {
                case "song":
                    ariaAttributes["role"] = "listitem";
                    ariaAttributes["aria-label"] = $"Song: {content}";
                    ariaAttributes["aria-description"] = "Selectable music track";
                    break;

                case "playlist":
                    ariaAttributes["role"] = "list";
                    ariaAttributes["aria-label"] = $"Playlist: {content}";
                    ariaAttributes["aria-description"] = "Collection of songs";
                    break;

                case "album":
                    ariaAttributes["role"] = "article";
                    ariaAttributes["aria-label"] = $"Album: {content}";
                    ariaAttributes["aria-description"] = "Music album with multiple tracks";
                    break;

                case "button":
                    ariaAttributes["role"] = "button";
                    ariaAttributes["aria-label"] = content;
                    ariaAttributes["aria-pressed"] = "false";
                    break;

                case "navigation":
                    ariaAttributes["role"] = "navigation";
                    ariaAttributes["aria-label"] = content;
                    break;

                default:
                    ariaAttributes["aria-label"] = content;
                    break;
            }

            return ariaAttributes;
        });
    }
}
