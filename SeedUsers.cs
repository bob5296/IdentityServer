using IdentityServer.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityServer;

public static class SeedUsers
{
    public static async Task SeedTestUsersAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        // List of test users to create
        var testUsers = new[]
        {
            new { Username = "alice", Email = "alice@example.com", Password = "Pass123$", FirstName = "Alice", LastName = "Smith" },
            new { Username = "bob", Email = "bob@example.com", Password = "Pass123$", FirstName = "Bob", LastName = "Johnson" },
            new { Username = "prabhakar", Email = "prabhakar@example.com", Password = "Pass123$", FirstName = "Prabhakar", LastName = "Kumar" }
        };

        foreach (var testUser in testUsers)
        {
            // Check if user already exists
            var existingUser = await userManager.FindByNameAsync(testUser.Username);
            if (existingUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = testUser.Username,
                    Email = testUser.Email,
                    EmailConfirmed = true,
                    FirstName = testUser.FirstName,
                    LastName = testUser.LastName
                };

                var result = await userManager.CreateAsync(user, testUser.Password);
                
                if (result.Succeeded)
                {
                    logger.LogInformation($"✅ Created test user: {testUser.Username}");
                }
                else
                {
                    logger.LogError($"❌ Failed to create user {testUser.Username}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                logger.LogInformation($"ℹ️  User {testUser.Username} already exists");
            }
        }
    }
}

