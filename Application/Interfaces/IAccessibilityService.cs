using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// Service interface for accessibility features
/// Implements WCAG 2.1 Level AA compliance
/// </summary>
public interface IAccessibilityService
{
    // Settings management
    Task<UserAccessibilitySettings?> GetUserSettingsAsync(int userId);
    Task<UserAccessibilitySettings> CreateOrUpdateSettingsAsync(int userId, UserAccessibilitySettings settings);
    Task<bool> DeleteUserSettingsAsync(int userId);
    
    // Text-to-Speech functionality
    Task<byte[]> ConvertTextToSpeechAsync(string text, string? voice = null, int? rate = null, int? volume = null);
    Task<string[]> GetAvailableVoicesAsync();
    
    // Accessibility validation
    Task<bool> ValidateAccessibilitySettingsAsync(UserAccessibilitySettings settings);
    
    // Content enhancement for accessibility
    Task<Dictionary<string, string>> GenerateAriaLabelsAsync(string content, string contentType);
}
