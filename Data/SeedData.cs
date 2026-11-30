using Microsoft.AspNetCore.Identity;

namespace helpdesk.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[]
        {
            IdentityConstants.RequesterRole,
            IdentityConstants.AgentRole,
            IdentityConstants.AdministratorRole
        })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
                }
            }
        }

        var email = configuration["SeedAdmin:Email"] ?? "admin@helpdesk.local";
        var password = configuration["SeedAdmin:Password"] ?? "Admin123!";
        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(admin, IdentityConstants.AdministratorRole))
        {
            await userManager.AddToRoleAsync(admin, IdentityConstants.AdministratorRole);
        }
    }
}
