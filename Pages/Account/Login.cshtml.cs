using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using IdentityServer.Data;
using Duende.IdentityServer.Services;

namespace IdentityServer.Pages.Account;

public class LoginModel : PageModel
{
    // ========================================
    // AUTHENTICATION SERVICES
    // ========================================
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IIdentityServerInteractionService _interaction;
    private readonly ILogger<LoginModel> _logger;

    public LoginModel(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        IIdentityServerInteractionService interaction,
        ILogger<LoginModel> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _interaction = interaction;
        _logger = logger;
    }

    [BindProperty]
    [Required]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    public bool RememberMe { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        _logger.LogInformation("Login page GET request");
        _logger.LogInformation("ReturnUrl from query: {ReturnUrl}", ReturnUrl);
        // Display the login page
    }

    public async Task<IActionResult> OnPostAsync()
    {
        _logger.LogInformation("=== LOGIN POST REQUEST RECEIVED ===");
        _logger.LogInformation("Username: {Username}", Username);
        _logger.LogInformation("ReturnUrl: {ReturnUrl}", ReturnUrl);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("ModelState is invalid");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                _logger.LogWarning("Validation error: {Error}", error.ErrorMessage);
            }
            return Page();
        }

        // ========================================
        // REAL AUTHENTICATION USING ASP.NET CORE IDENTITY
        // ========================================

        // 1. Find user in database by username or email
        _logger.LogInformation("Attempting to find user: {Username}", Username);
        var user = await _userManager.FindByNameAsync(Username)
                   ?? await _userManager.FindByEmailAsync(Username);

        if (user == null)
        {
            _logger.LogWarning("User not found: {Username}", Username);
            ErrorMessage = "Invalid username or password";
            return Page();
        }

        _logger.LogInformation("User found: {UserId}", user.Id);

        // 2. Validate password against hashed password in database
        var result = await _signInManager.PasswordSignInAsync(
            user,
            Password,
            RememberMe,
            lockoutOnFailure: true  // Lock account after failed attempts
        );

        // 3. Check authentication result
        if (result.Succeeded)
        {
            // ✅ Authentication successful!
            _logger.LogInformation("Password verification successful for user: {Username}", Username);

            // Check if we need to redirect back to IdentityServer (external OAuth flow)
            if (!string.IsNullOrEmpty(ReturnUrl) && ReturnUrl != "/")
            {
                // Validate the return URL is safe
                if (_interaction.IsValidReturnUrl(ReturnUrl) || Url.IsLocalUrl(ReturnUrl))
                {
                    _logger.LogInformation("Redirecting to ReturnUrl: {ReturnUrl}", ReturnUrl);
                    return Redirect(ReturnUrl);
                }
            }

            // ========================================
            // INITIATE OAuth 2.0 AUTHORIZATION CODE + PKCE FLOW
            // ========================================
            // After password verification, redirect to OAuth authorize endpoint
            // to get an authorization code, which will be exchanged for tokens

            // Generate PKCE code verifier (43-128 characters, cryptographically random)
            var codeVerifier = GenerateCodeVerifier();
            
            // Generate code challenge using SHA256 (industry standard)
            var codeChallenge = GenerateCodeChallenge(codeVerifier);
            
            // Generate random state for CSRF protection
            var state = Guid.NewGuid().ToString("N");
            
            // Store code verifier and state in session for later verification
            HttpContext.Session.SetString("code_verifier", codeVerifier);
            HttpContext.Session.SetString("oauth_state", state);
            
            _logger.LogInformation("PKCE code verifier generated and stored in session");
            _logger.LogInformation("State: {State}", state);
            
            // Build the authorization URL with PKCE parameters
            var authorizeUrl = BuildAuthorizeUrl(codeChallenge, state);
            
            _logger.LogInformation("Redirecting to OAuth authorize endpoint: {AuthorizeUrl}", authorizeUrl);
            
            return Redirect(authorizeUrl);
        }

        if (result.IsLockedOut)
        {
            ErrorMessage = "Account locked due to multiple failed login attempts. Try again later.";
            return Page();
        }

        if (result.RequiresTwoFactor)
        {
            // Redirect to 2FA page (you'd need to create this)
            return RedirectToPage("/Account/LoginWith2fa", new { ReturnUrl });
        }

        // ❌ Authentication failed
        ErrorMessage = "Invalid username or password";
        return Page();
    }

    private static string GenerateCodeVerifier()
    {
        var bytes = new byte[32];
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");
    }

    private static string GenerateCodeChallenge(string codeVerifier)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var challengeBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(codeVerifier));
        return Convert.ToBase64String(challengeBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");
    }

    private string BuildAuthorizeUrl(string codeChallenge, string state)
    {
        // OAuth 2.0 Authorization Code + PKCE parameters
        // Using spa-client configured in Config.cs
        var parameters = new Dictionary<string, string>
        {
            { "client_id", "spa-client" },
            { "redirect_uri", $"{Request.Scheme}://{Request.Host}/Callback" },
            { "response_type", "code" },
            { "scope", "openid profile email api1" },
            { "state", state },
            { "code_challenge", codeChallenge },
            { "code_challenge_method", "S256" }  // SHA256 - industry standard
        };

        var queryString = string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
        return $"/connect/authorize?{queryString}";
    }
}

