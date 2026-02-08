namespace IdentityServer.Infrastructure.Authorization;

/// <summary>
/// Centralized authorization policies for admin panel
/// </summary>
public static class AdminPolicies
{
    // ========================================
    // POLICY NAMES
    // ========================================
    
    public const string RequireAdminRole = "RequireAdminRole";
    public const string RequireSuperAdminRole = "RequireSuperAdminRole";
    public const string RequireUserManagementPermission = "RequireUserManagementPermission";
    public const string RequireRoleManagementPermission = "RequireRoleManagementPermission";
    public const string RequireClientManagementPermission = "RequireClientManagementPermission";
    
    // ========================================
    // ROLE NAMES
    // ========================================
    
    public const string AdminRoleName = "Admin";
    public const string SuperAdminRoleName = "SuperAdmin";
    public const string UserManagerRoleName = "UserManager";
    public const string RoleManagerRoleName = "RoleManager";
    public const string ClientManagerRoleName = "ClientManager";
}

