using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Duende.IdentityServer.Services;
using IdentityServer.Data;

namespace IdentityServer.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IIdentityServerInteractionService _interaction;
    private readonly ILogger<LogoutModel> _logger;

    public LogoutModel(
        SignInManager<ApplicationUser> signInManager,
        IIdentityServerInteractionService interaction,
        ILogger<LogoutModel> logger)
    {
        _signInManager = signInManager;
        _interaction = interaction;
        _logger = logger;
    }

    [BindProperty(SupportsGet = true)]
    public string? LogoutId { get; set; }

    public bool ShowLogoutPrompt { get; set; } = true;
    public string? PostLogoutRedirectUri { get; set; }
    public string? ClientName { get; set; }
    public string? SignOutIframeUrl { get; set; }
    public bool AutomaticRedirectAfterSignOut { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        _logger.LogInformation("Logout GET request. LogoutId: {LogoutId}", LogoutId);

        // Get logout context from IdentityServer
        var context = await _interaction.GetLogoutContextAsync(LogoutId);

        // If the logout was initiated by IdentityServer (via a client), we may skip the prompt
        if (context?.ShowSignoutPrompt == false)
        {
            // No need to show prompt, perform logout directly
            return await OnPostAsync();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        _logger.LogInformation("=== LOGOUT POST REQUEST ===");

        // Get logout context
        var logoutContext = await _interaction.GetLogoutContextAsync(LogoutId);

        // ========================================
        // 1. SIGN OUT FROM ASP.NET CORE IDENTITY
        // ========================================
        // This clears the authentication cookie
        if (User?.Identity?.IsAuthenticated == true)
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User signed out from ASP.NET Core Identity");
        }

        // ========================================
        // 2. CLEAR SESSION DATA
        // ========================================
        _logger.LogInformation("Session cleared");

        // ========================================
        // 3. BUILD LOGOUT RESPONSE
        // ========================================
        // Prepare data for the logged-out view
        PostLogoutRedirectUri = logoutContext?.PostLogoutRedirectUri;
        ClientName = logoutContext?.ClientName ?? logoutContext?.ClientId;
        SignOutIframeUrl = logoutContext?.SignOutIFrameUrl;
        AutomaticRedirectAfterSignOut = true;

        _logger.LogInformation("PostLogoutRedirectUri: {Uri}", PostLogoutRedirectUri);
        _logger.LogInformation("ClientName: {ClientName}", ClientName);

        // If we have a post logout redirect URI, redirect directly to it
        if (!string.IsNullOrEmpty(PostLogoutRedirectUri))
        {
            return Redirect(PostLogoutRedirectUri);
        }

        // Otherwise show the logged out page
        return RedirectToPage("LoggedOut", new 
        { 
            PostLogoutRedirectUri, 
            ClientName,
            SignOutIframeUrl 
        });
    }
}

