using Duende.IdentityServer.Models;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        [
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
        ];

    public static IEnumerable<ApiScope> ApiScopes =>
        [
            new ApiScope("api1", "API Access"),
        ];

    public static IEnumerable<ApiResource> ApiResources =>
        [
            new ApiResource("api", "My API")
            {
                Scopes = { "api1" },
                UserClaims = { "role", "email" }
            }
        ];

    public static IEnumerable<Client> Clients =>
        [
            new Client
            {
                ClientId = "spa-client",
                ClientName = "React SPA",

                RequireClientSecret = false,
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireConsent = false,

                RedirectUris = {
                    "http://localhost:3000/callback",
                    "http://localhost:3000/silent-renew",
                },
                PostLogoutRedirectUris = {
                    "http://localhost:3000/login",
                },
                AllowedCorsOrigins = {
                    "http://localhost:3000",
                },

                AllowedScopes = {
                    "openid",
                    "profile",
                    "email",
                    "api1",
                },

                AccessTokenLifetime = 3600,
                AllowAccessTokensViaBrowser = true,
                AllowOfflineAccess = true,
                UpdateAccessTokenClaimsOnRefresh = true,
                RefreshTokenUsage = TokenUsage.OneTimeOnly,
                RefreshTokenExpiration = TokenExpiration.Sliding,
                SlidingRefreshTokenLifetime = 86400,
            },
        ];
}

