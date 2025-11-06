using Domain.Entities;

namespace Application.Contracts;

/// <summary>
/// Repository contract for accessibility settings persistence
/// </summary>
public interface IAccessibilityRepository
{
    Task<UserAccessibilitySettings?> GetByUserIdAsync(int userId);
    Task<UserAccessibilitySettings> CreateAsync(UserAccessibilitySettings settings);
    Task<UserAccessibilitySettings> UpdateAsync(UserAccessibilitySettings settings);
    Task<bool> DeleteAsync(int userId);
    Task<bool> ExistsAsync(int userId);
}
