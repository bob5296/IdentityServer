using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityServer.Pages.Account;

public class LoggedOutModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? PostLogoutRedirectUri { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ClientName { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SignOutIframeUrl { get; set; }

    public bool AutomaticRedirectAfterSignOut { get; set; } = false;

    public void OnGet()
    {
        // Page displays logout confirmation
        // AutomaticRedirectAfterSignOut can be set to true if you want auto-redirect
    }
}
