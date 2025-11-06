namespace Musify.DTOs.AccessibilityDTOs;

/// <summary>
/// DTO for accessibility settings request with ARIA-compliant attributes
/// </summary>
public class AccessibilitySettingsRequestDTO
{
    // Text-to-Speech settings
    public bool? TextToSpeechEnabled { get; set; }
    public int? SpeechRate { get; set; } // 50-200% range
    public int? SpeechVolume { get; set; } // 0-100% range
    public string? SpeechVoice { get; set; }
    
    // Visual accessibility
    public bool? HighContrastMode { get; set; }
    public string? ColorScheme { get; set; } // default, dark, high-contrast
    public int? FontSize { get; set; } // 100-200% range
    public bool? ReduceMotion { get; set; }
    
    // Screen reader optimization
    public bool? ScreenReaderOptimized { get; set; }
    public bool? KeyboardNavigationOnly { get; set; }
    
    // Audio descriptions for content
    public bool? AudioDescriptionsEnabled { get; set; }
}
