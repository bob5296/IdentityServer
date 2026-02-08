using IdentityServer.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityServer.Data.Repositories;

/// <summary>
/// Repository implementation for user data access
/// Uses UserManager for Identity operations
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public UserRepository(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // ========================================
    // QUERY OPERATIONS
    // ========================================

    public async Task<IEnumerable<ApplicationUser>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
    {
        return await _userManager.Users
            .OrderBy(u => u.UserName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<ApplicationUser?> GetByIdAsync(string userId)
    {
        return await _userManager.FindByIdAsync(userId);
    }

    public async Task<ApplicationUser?> GetByUsernameAsync(string username)
    {
        return await _userManager.FindByNameAsync(username);
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email);
    }

    public async Task<IEnumerable<ApplicationUser>> SearchAsync(string searchTerm)
    {
        var lowerSearchTerm = searchTerm.ToLower();
        
        return await _userManager.Users
            .Where(u => 
                u.UserName!.ToLower().Contains(lowerSearchTerm) ||
                u.Email!.ToLower().Contains(lowerSearchTerm) ||
                u.FirstName.ToLower().Contains(lowerSearchTerm) ||
                u.LastName.ToLower().Contains(lowerSearchTerm))
            .OrderBy(u => u.UserName)
            .ToListAsync();
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _userManager.Users.CountAsync();
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _userManager.FindByNameAsync(username) != null;
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email) != null;
    }

    // ========================================
    // COMMAND OPERATIONS
    // ========================================

    public async Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
    {
        return await _userManager.CreateAsync(user, password);
    }

    public async Task<IdentityResult> UpdateAsync(ApplicationUser user)
    {
        return await _userManager.UpdateAsync(user);
    }

    public async Task<IdentityResult> DeleteAsync(ApplicationUser user)
    {
        return await _userManager.DeleteAsync(user);
    }

    // ========================================
    // ROLE OPERATIONS
    // ========================================

    public async Task<IList<string>> GetRolesAsync(ApplicationUser user)
    {
        return await _userManager.GetRolesAsync(user);
    }

    public async Task<IdentityResult> AddToRolesAsync(ApplicationUser user, IEnumerable<string> roles)
    {
        return await _userManager.AddToRolesAsync(user, roles);
    }

    public async Task<IdentityResult> RemoveFromRolesAsync(ApplicationUser user, IEnumerable<string> roles)
    {
        return await _userManager.RemoveFromRolesAsync(user, roles);
    }

    public async Task<bool> IsInRoleAsync(ApplicationUser user, string role)
    {
        return await _userManager.IsInRoleAsync(user, role);
    }

    // ========================================
    // LOCKOUT OPERATIONS
    // ========================================

    public async Task<IdentityResult> LockUserAsync(ApplicationUser user, DateTimeOffset lockoutEnd)
    {
        return await _userManager.SetLockoutEndDateAsync(user, lockoutEnd);
    }

    public async Task<IdentityResult> UnlockUserAsync(ApplicationUser user)
    {
        return await _userManager.SetLockoutEndDateAsync(user, null);
    }

    public async Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string newPassword)
    {
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return await _userManager.ResetPasswordAsync(user, token, newPassword);
    }

    public async Task<IEnumerable<ApplicationUser>> GetLockedUsersAsync()
    {
        return await _userManager.Users
            .Where(u => u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow)
            .ToListAsync();
    }
}

