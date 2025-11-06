namespace Musify.DTOs.AccessibilityDTOs;

/// <summary>
/// DTO for accessibility settings response with ARIA labels
/// </summary>
public class AccessibilitySettingsResponseDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    
    // Text-to-Speech settings
    public bool TextToSpeechEnabled { get; set; }
    public int SpeechRate { get; set; }
    public int SpeechVolume { get; set; }
    public string SpeechVoice { get; set; }
    
    // Visual accessibility
    public bool HighContrastMode { get; set; }
    public string ColorScheme { get; set; }
    public int FontSize { get; set; }
    public bool ReduceMotion { get; set; }
    
    // Screen reader optimization
    public bool ScreenReaderOptimized { get; set; }
    public bool KeyboardNavigationOnly { get; set; }
    
    // Audio descriptions
    public bool AudioDescriptionsEnabled { get; set; }
    
    // Metadata
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
