using Domain.Entities;
using Musify.DTOs.AccessibilityDTOs;

namespace Musify.Mapping;

/// <summary>
/// Mapping extensions for accessibility DTOs
/// </summary>
public static class AccessibilityMappingExtensions
{
    public static AccessibilitySettingsResponseDTO ToResponseDTO(this UserAccessibilitySettings settings)
    {
        return new AccessibilitySettingsResponseDTO
        {
            Id = settings.Id,
            UserId = settings.UserId,
            TextToSpeechEnabled = settings.TextToSpeechEnabled,
            SpeechRate = settings.SpeechRate,
            SpeechVolume = settings.SpeechVolume,
            SpeechVoice = settings.SpeechVoice,
            HighContrastMode = settings.HighContrastMode,
            ColorScheme = settings.ColorScheme,
            FontSize = settings.FontSize,
            ReduceMotion = settings.ReduceMotion,
            ScreenReaderOptimized = settings.ScreenReaderOptimized,
            KeyboardNavigationOnly = settings.KeyboardNavigationOnly,
            AudioDescriptionsEnabled = settings.AudioDescriptionsEnabled,
            CreatedAt = settings.CreatedAt,
            UpdatedAt = settings.UpdatedAt
        };
    }

    public static UserAccessibilitySettings ToEntity(this AccessibilitySettingsRequestDTO dto, int userId)
    {
        return new UserAccessibilitySettings
        {
            UserId = userId,
            TextToSpeechEnabled = dto.TextToSpeechEnabled ?? false,
            SpeechRate = dto.SpeechRate ?? 100,
            SpeechVolume = dto.SpeechVolume ?? 100,
            SpeechVoice = dto.SpeechVoice ?? "default",
            HighContrastMode = dto.HighContrastMode ?? false,
            ColorScheme = dto.ColorScheme ?? "default",
            FontSize = dto.FontSize ?? 100,
            ReduceMotion = dto.ReduceMotion ?? false,
            ScreenReaderOptimized = dto.ScreenReaderOptimized ?? false,
            KeyboardNavigationOnly = dto.KeyboardNavigationOnly ?? false,
            AudioDescriptionsEnabled = dto.AudioDescriptionsEnabled ?? false
        };
    }

    public static void UpdateFromDTO(this UserAccessibilitySettings settings, AccessibilitySettingsRequestDTO dto)
    {
        if (dto.TextToSpeechEnabled.HasValue)
            settings.TextToSpeechEnabled = dto.TextToSpeechEnabled.Value;
        
        if (dto.SpeechRate.HasValue)
            settings.SpeechRate = dto.SpeechRate.Value;
        
        if (dto.SpeechVolume.HasValue)
            settings.SpeechVolume = dto.SpeechVolume.Value;
        
        if (!string.IsNullOrEmpty(dto.SpeechVoice))
            settings.SpeechVoice = dto.SpeechVoice;
        
        if (dto.HighContrastMode.HasValue)
            settings.HighContrastMode = dto.HighContrastMode.Value;
        
        if (!string.IsNullOrEmpty(dto.ColorScheme))
            settings.ColorScheme = dto.ColorScheme;
        
        if (dto.FontSize.HasValue)
            settings.FontSize = dto.FontSize.Value;
        
        if (dto.ReduceMotion.HasValue)
            settings.ReduceMotion = dto.ReduceMotion.Value;
        
        if (dto.ScreenReaderOptimized.HasValue)
            settings.ScreenReaderOptimized = dto.ScreenReaderOptimized.Value;
        
        if (dto.KeyboardNavigationOnly.HasValue)
            settings.KeyboardNavigationOnly = dto.KeyboardNavigationOnly.Value;
        
        if (dto.AudioDescriptionsEnabled.HasValue)
            settings.AudioDescriptionsEnabled = dto.AudioDescriptionsEnabled.Value;
        
        settings.UpdatedAt = DateTime.UtcNow;
    }
}
