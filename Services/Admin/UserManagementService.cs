using IdentityServer.Data;
using IdentityServer.Data.Repositories;
using IdentityServer.Models.Admin.ViewModels;

namespace IdentityServer.Services.Admin;

/// <summary>
/// Service implementation for user management operations
/// Contains business logic for user CRUD operations
/// </summary>
public class UserManagementService : IUserManagementService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserManagementService> _logger;

    public UserManagementService(
        IUserRepository userRepository,
        ILogger<UserManagementService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    // ========================================
    // QUERY OPERATIONS
    // ========================================

    public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10)
    {
        var users = await _userRepository.GetAllAsync(pageNumber, pageSize);
        var viewModels = new List<UserViewModel>();

        foreach (var user in users)
        {
            var roles = await _userRepository.GetRolesAsync(user);
            viewModels.Add(MapToViewModel(user, roles));
        }

        return viewModels;
    }

    public async Task<UserViewModel?> GetUserByIdAsync(string userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return null;

        var roles = await _userRepository.GetRolesAsync(user);
        return MapToViewModel(user, roles);
    }

    public async Task<IEnumerable<UserViewModel>> SearchUsersAsync(string searchTerm)
    {
        var users = await _userRepository.SearchAsync(searchTerm);
        var viewModels = new List<UserViewModel>();

        foreach (var user in users)
        {
            var roles = await _userRepository.GetRolesAsync(user);
            viewModels.Add(MapToViewModel(user, roles));
        }

        return viewModels;
    }

    public async Task<int> GetTotalUsersCountAsync()
    {
        return await _userRepository.GetTotalCountAsync();
    }

    // ========================================
    // COMMAND OPERATIONS
    // ========================================

    public async Task<(bool Success, string? ErrorMessage)> CreateUserAsync(CreateUserViewModel model)
    {
        try
        {
            // Validate username doesn't exist
            if (await _userRepository.ExistsByUsernameAsync(model.UserName))
            {
                return (false, $"Username '{model.UserName}' is already taken.");
            }

            // Validate email doesn't exist
            if (await _userRepository.ExistsByEmailAsync(model.Email))
            {
                return (false, $"Email '{model.Email}' is already registered.");
            }

            // Create user entity
            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = model.EmailConfirmed
            };

            // Create user with password
            var result = await _userRepository.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to create user: {errors}");
            }

            // Assign roles if any
            if (model.SelectedRoles.Any())
            {
                var roleResult = await _userRepository.AddToRolesAsync(user, model.SelectedRoles);
                if (!roleResult.Succeeded)
                {
                    _logger.LogWarning("User created but failed to assign roles: {Errors}", 
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
            }

            _logger.LogInformation("User {Username} created successfully", model.UserName);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user {Username}", model.UserName);
            return (false, "An unexpected error occurred while creating the user.");
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(EditUserViewModel model)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
            {
                return (false, "User not found.");
            }

            // Update user properties
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.EmailConfirmed = model.EmailConfirmed;

            var result = await _userRepository.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to update user: {errors}");
            }

            // Update roles
            var currentRoles = await _userRepository.GetRolesAsync(user);
            var rolesToRemove = currentRoles.Except(model.SelectedRoles).ToList();
            var rolesToAdd = model.SelectedRoles.Except(currentRoles).ToList();

            if (rolesToRemove.Any())
            {
                await _userRepository.RemoveFromRolesAsync(user, rolesToRemove);
            }

            if (rolesToAdd.Any())
            {
                await _userRepository.AddToRolesAsync(user, rolesToAdd);
            }

            _logger.LogInformation("User {Username} updated successfully", model.UserName);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", model.Id);
            return (false, "An unexpected error occurred while updating the user.");
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(string userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            var result = await _userRepository.DeleteAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to delete user: {errors}");
            }

            _logger.LogInformation("User {Username} deleted successfully", user.UserName);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", userId);
            return (false, "An unexpected error occurred while deleting the user.");
        }
    }

    // ========================================
    // ROLE MANAGEMENT
    // ========================================

    public async Task<IEnumerable<string>> GetUserRolesAsync(string userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return Enumerable.Empty<string>();

        return await _userRepository.GetRolesAsync(user);
    }

    public async Task<(bool Success, string? ErrorMessage)> AssignRolesToUserAsync(string userId, IEnumerable<string> roles)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            var result = await _userRepository.AddToRolesAsync(user, roles);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to assign roles: {errors}");
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning roles to user {UserId}", userId);
            return (false, "An unexpected error occurred.");
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> RemoveRoleFromUserAsync(string userId, string roleName)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            var result = await _userRepository.RemoveFromRolesAsync(user, new[] { roleName });

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to remove role: {errors}");
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing role from user {UserId}", userId);
            return (false, "An unexpected error occurred.");
        }
    }

    // ========================================
    // USER STATUS MANAGEMENT
    // ========================================

    public async Task<(bool Success, string? ErrorMessage)> LockUserAsync(string userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            var lockoutEnd = DateTimeOffset.UtcNow.AddYears(100); // Permanent lock
            var result = await _userRepository.LockUserAsync(user, lockoutEnd);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to lock user: {errors}");
            }

            _logger.LogInformation("User {Username} locked", user.UserName);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error locking user {UserId}", userId);
            return (false, "An unexpected error occurred.");
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> UnlockUserAsync(string userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            var result = await _userRepository.UnlockUserAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to unlock user: {errors}");
            }

            _logger.LogInformation("User {Username} unlocked", user.UserName);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unlocking user {UserId}", userId);
            return (false, "An unexpected error occurred.");
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> ResetPasswordAsync(string userId, string newPassword)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            var result = await _userRepository.ResetPasswordAsync(user, newPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to reset password: {errors}");
            }

            _logger.LogInformation("Password reset for user {Username}", user.UserName);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user {UserId}", userId);
            return (false, "An unexpected error occurred.");
        }
    }

    // ========================================
    // HELPER METHODS
    // ========================================

    private UserViewModel MapToViewModel(ApplicationUser user, IList<string> roles)
    {
        return new UserViewModel
        {
            Id = user.Id,
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            EmailConfirmed = user.EmailConfirmed,
            LockoutEnd = user.LockoutEnd,
            Roles = roles.ToList()
        };
    }
}

