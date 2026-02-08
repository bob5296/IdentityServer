using IdentityServer.Data;
using Microsoft.AspNetCore.Identity;

namespace IdentityServer.Data.Repositories;

/// <summary>
/// Repository interface for user data access operations
/// Abstracts database operations from business logic
/// </summary>
public interface IUserRepository
{
    // ========================================
    // QUERY OPERATIONS
    // ========================================
    
    /// <summary>
    /// Get all users with pagination
    /// </summary>
    Task<IEnumerable<ApplicationUser>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
    
    /// <summary>
    /// Get user by ID
    /// </summary>
    Task<ApplicationUser?> GetByIdAsync(string userId);
    
    /// <summary>
    /// Get user by username
    /// </summary>
    Task<ApplicationUser?> GetByUsernameAsync(string username);
    
    /// <summary>
    /// Get user by email
    /// </summary>
    Task<ApplicationUser?> GetByEmailAsync(string email);
    
    /// <summary>
    /// Search users by term (username, email, name)
    /// </summary>
    Task<IEnumerable<ApplicationUser>> SearchAsync(string searchTerm);
    
    /// <summary>
    /// Get total user count
    /// </summary>
    Task<int> GetTotalCountAsync();
    
    /// <summary>
    /// Check if user exists by username
    /// </summary>
    Task<bool> ExistsByUsernameAsync(string username);
    
    /// <summary>
    /// Check if user exists by email
    /// </summary>
    Task<bool> ExistsByEmailAsync(string email);
    
    // ========================================
    // COMMAND OPERATIONS
    // ========================================
    
    /// <summary>
    /// Create a new user
    /// </summary>
    Task<IdentityResult> CreateAsync(ApplicationUser user, string password);
    
    /// <summary>
    /// Update existing user
    /// </summary>
    Task<IdentityResult> UpdateAsync(ApplicationUser user);
    
    /// <summary>
    /// Delete user
    /// </summary>
    Task<IdentityResult> DeleteAsync(ApplicationUser user);
    
    // ========================================
    // ROLE OPERATIONS
    // ========================================
    
    /// <summary>
    /// Get roles assigned to user
    /// </summary>
    Task<IList<string>> GetRolesAsync(ApplicationUser user);
    
    /// <summary>
    /// Add user to roles
    /// </summary>
    Task<IdentityResult> AddToRolesAsync(ApplicationUser user, IEnumerable<string> roles);
    
    /// <summary>
    /// Remove user from roles
    /// </summary>
    Task<IdentityResult> RemoveFromRolesAsync(ApplicationUser user, IEnumerable<string> roles);
    
    /// <summary>
    /// Check if user is in role
    /// </summary>
    Task<bool> IsInRoleAsync(ApplicationUser user, string role);
    
    // ========================================
    // LOCKOUT OPERATIONS
    // ========================================
    
    /// <summary>
    /// Lock user account
    /// </summary>
    Task<IdentityResult> LockUserAsync(ApplicationUser user, DateTimeOffset lockoutEnd);
    
    /// <summary>
    /// Unlock user account
    /// </summary>
    Task<IdentityResult> UnlockUserAsync(ApplicationUser user);
    
    /// <summary>
    /// Reset user password
    /// </summary>
    Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string newPassword);
    
    /// <summary>
    /// Get users with lockout enabled
    /// </summary>
    Task<IEnumerable<ApplicationUser>> GetLockedUsersAsync();
}

