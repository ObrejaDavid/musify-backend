namespace Musify.DTOs.AccessibilityDTOs;

/// <summary>
/// DTO for content with accessibility metadata (ARIA labels, alt text)
/// </summary>
public class AccessibleContentDTO
{
    public string Content { get; set; }
    public string AriaLabel { get; set; }
    public string AriaDescription { get; set; }
    public string Role { get; set; }
    public Dictionary<string, string> AriaAttributes { get; set; } = new();
}
