using BeautyManager.Application.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace BeautyManager.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IConfiguration configuration)
    {
        string[] roles =
        [
            AppRoles.Admin,
            AppRoles.Operator
        ];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSuccess(
                    await roleManager.CreateAsync(
                        new IdentityRole<Guid>(role)));
            }
        }

        var admins = await userManager
            .GetUsersInRoleAsync(AppRoles.Admin);

        if (admins.Count > 0)
            return;

        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Credenziali amministratore non configurate.");
        }

        var existingUser = await userManager
            .FindByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "Esiste già un utente con questa email.");
        }

        var admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FirstName = "Amministratore",
            LastName = "Beauty Manager",
            EmailConfirmed = true,
            IsActive = true,
            LockoutEnabled = true
        };

        EnsureSuccess(
            await userManager.CreateAsync(admin, password));

        EnsureSuccess(
            await userManager.AddToRoleAsync(
                admin, AppRoles.Admin));
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (result.Succeeded)
            return;

        var errors = string.Join(
            "; ",
            result.Errors.Select(x => x.Description));

        throw new InvalidOperationException(errors);
    }
}