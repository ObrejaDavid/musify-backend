namespace Domain.Entities;

/// <summary>
/// Entity for storing user accessibility preferences
/// Supports ARIA standards and WCAG 2.1 Level AA guidelines
/// </summary>
public class UserAccessibilitySettings
{
    public int Id { get; set; }
    public int UserId { get; set; }
    
    // Text-to-Speech settings
    public bool TextToSpeechEnabled { get; set; }
    public int SpeechRate { get; set; } = 100; // 50-200% range
    public int SpeechVolume { get; set; } = 100; // 0-100% range
    public string SpeechVoice { get; set; } = "default";
    
    // Visual accessibility
    public bool HighContrastMode { get; set; }
    public string ColorScheme { get; set; } = "default"; // default, dark, high-contrast
    public int FontSize { get; set; } = 100; // 100-200% range
    public bool ReduceMotion { get; set; }
    
    // Screen reader optimization
    public bool ScreenReaderOptimized { get; set; }
    public bool KeyboardNavigationOnly { get; set; }
    
    // Audio descriptions for content
    public bool AudioDescriptionsEnabled { get; set; }
    
    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public User User { get; set; }
}
