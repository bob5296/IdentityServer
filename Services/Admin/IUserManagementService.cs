using IdentityServer.Models.Admin.ViewModels;

namespace IdentityServer.Services.Admin;

/// <summary>
/// Service interface for user management operations
/// Follows Interface Segregation Principle (ISP)
/// </summary>
public interface IUserManagementService
{
    // ========================================
    // QUERY OPERATIONS (Read)
    // ========================================
    
    /// <summary>
    /// Get all users with pagination
    /// </summary>
    Task<IEnumerable<UserViewModel>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10);
    
    /// <summary>
    /// Get user by ID
    /// </summary>
    Task<UserViewModel?> GetUserByIdAsync(string userId);
    
    /// <summary>
    /// Search users by criteria
    /// </summary>
    Task<IEnumerable<UserViewModel>> SearchUsersAsync(string searchTerm);
    
    /// <summary>
    /// Get total user count
    /// </summary>
    Task<int> GetTotalUsersCountAsync();
    
    // ========================================
    // COMMAND OPERATIONS (Create, Update, Delete)
    // ========================================
    
    /// <summary>
    /// Create a new user
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> CreateUserAsync(CreateUserViewModel model);
    
    /// <summary>
    /// Update existing user
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(EditUserViewModel model);
    
    /// <summary>
    /// Delete user by ID
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(string userId);
    
    // ========================================
    // ROLE MANAGEMENT
    // ========================================
    
    /// <summary>
    /// Get roles assigned to user
    /// </summary>
    Task<IEnumerable<string>> GetUserRolesAsync(string userId);
    
    /// <summary>
    /// Assign roles to user
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> AssignRolesToUserAsync(string userId, IEnumerable<string> roles);
    
    /// <summary>
    /// Remove role from user
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> RemoveRoleFromUserAsync(string userId, string roleName);
    
    // ========================================
    // USER STATUS MANAGEMENT
    // ========================================
    
    /// <summary>
    /// Lock user account
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> LockUserAsync(string userId);
    
    /// <summary>
    /// Unlock user account
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> UnlockUserAsync(string userId);
    
    /// <summary>
    /// Reset user password
    /// </summary>
    Task<(bool Success, string? ErrorMessage)> ResetPasswordAsync(string userId, string newPassword);
}

