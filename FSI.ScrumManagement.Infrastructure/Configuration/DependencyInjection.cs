using FSI.ScrumManagement.Domain.Interfaces;
using FSI.ScrumManagement.Infrastructure.Repositories;
using FSI.ScrumManagement.Infrastructure.UnitOfWork;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FSI.ScrumManagement.Infrastructure.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddScoped<IProjectRepository>(sp => new ProjectRepository(connectionString));
            services.AddScoped<ISprintRepository>(sp => new SprintRepository(connectionString));
            services.AddScoped<IBacklogItemRepository>(sp => new BacklogItemRepository(connectionString));

            services.AddScoped<IUnitOfWork>(sp => new UnitOfWork(connectionString));

            return services;
        }
    }
}