using BeautyManager.Application.Interfaces;
using BeautyManager.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BeautyManager.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<
            ICustomerService,
            CustomerService>();

        services.AddScoped<
            IServiceService,
            ServiceService>();

        services.AddScoped<
            IAppointmentService,
            AppointmentService>();

        return services;
    }
}