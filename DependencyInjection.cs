using ExpenseManagement.Application.Interfaces;
using ExpenseManagement.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services)
        {
            // Services
            services.AddScoped<IDashboardService, DashboardService>();

            return services;
        }
    }
}
