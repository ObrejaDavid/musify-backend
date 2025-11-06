using Application.Contracts;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// Repository for accessibility settings with EF Core
/// </summary>
public class AccessibilityRepository : IAccessibilityRepository
{
    private readonly MusifyDbContext _context;

    public AccessibilityRepository(MusifyDbContext context)
    {
        _context = context;
    }

    public async Task<UserAccessibilitySettings?> GetByUserIdAsync(int userId)
    {
        return await _context.UserAccessibilitySettings
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task<UserAccessibilitySettings> CreateAsync(UserAccessibilitySettings settings)
    {
        _context.UserAccessibilitySettings.Add(settings);
        await _context.SaveChangesAsync();
        return settings;
    }

    public async Task<UserAccessibilitySettings> UpdateAsync(UserAccessibilitySettings settings)
    {
        _context.UserAccessibilitySettings.Update(settings);
        await _context.SaveChangesAsync();
        return settings;
    }

    public async Task<bool> DeleteAsync(int userId)
    {
        var settings = await GetByUserIdAsync(userId);
        if (settings == null)
            return false;

        _context.UserAccessibilitySettings.Remove(settings);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int userId)
    {
        return await _context.UserAccessibilitySettings
            .AnyAsync(s => s.UserId == userId);
    }
}
