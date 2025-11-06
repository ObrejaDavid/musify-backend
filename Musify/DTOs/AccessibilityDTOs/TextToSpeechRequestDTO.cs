namespace Musify.DTOs.AccessibilityDTOs;

/// <summary>
/// DTO for text-to-speech conversion request
/// </summary>
public class TextToSpeechRequestDTO
{
    public string Text { get; set; }
    public string? Voice { get; set; }
    public int? Rate { get; set; }
    public int? Volume { get; set; }
    public string Language { get; set; } = "en-US";
}
