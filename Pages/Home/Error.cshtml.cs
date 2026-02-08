using Microsoft.AspNetCore.Mvc.RazorPages;
using Duende.IdentityServer.Services;

namespace IdentityServer.Pages.Home;

public class ErrorModel : PageModel
{
    private readonly IIdentityServerInteractionService _interaction;

    public ErrorModel(IIdentityServerInteractionService interaction)
    {
        _interaction = interaction;
    }

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(string errorId)
    {
        if (!string.IsNullOrEmpty(errorId))
        {
            var errorDetails = await _interaction.GetErrorContextAsync(errorId);
            if (errorDetails != null)
            {
                ErrorMessage = errorDetails.ErrorDescription ?? errorDetails.Error;
            }
        }
    }
}