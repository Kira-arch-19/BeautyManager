using BeautyManager.Infrastructure.Identity;
using BeautyManager.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BeautyManager.Application.Interfaces;
using BeautyManager.Infrastructure.Persistence.Repositories;

namespace BeautyManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database configuration

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string non configurata.");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        // Identity configuration

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(
            options =>
            {
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;

                options.User.RequireUniqueEmail = true;

                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // Authentication cookie configuration

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";

            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;

            options.Cookie.Name = "BeautyManager.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;

            // Validate authenticated users

            options.Events.OnValidatePrincipal = async context =>
            {
                await SecurityStampValidator
                    .ValidatePrincipalAsync(context);

                if (context.Principal?.Identity?.IsAuthenticated != true)
                    return;

                var userManager = context.HttpContext.RequestServices
                    .GetRequiredService<UserManager<ApplicationUser>>();

                var user = await userManager.GetUserAsync(
                    context.Principal);

                if (user is null || !user.IsActive)
                {
                    context.RejectPrincipal();

                    await context.HttpContext.SignOutAsync(
                        IdentityConstants.ApplicationScheme);
                }
            };
        });
services.AddScoped<
    ICustomerRepository,
    CustomerRepository>();

services.AddScoped<
    IServiceRepository,
    ServiceRepository>();

services.AddScoped<
    IAppointmentRepository,
    AppointmentRepository>();

return services;
    }
}