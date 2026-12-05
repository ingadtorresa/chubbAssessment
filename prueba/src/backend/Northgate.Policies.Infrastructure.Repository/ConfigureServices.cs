using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Northgate.Policies.Infrastructure.Data;
using Northgate.Policies.Infrastructure.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Infrastructure.Repository
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("NorthgateConnection")
                ?? throw new InvalidOperationException("Connection string 'NorthgateConnection' is not configured.");

            services.AddDbContext<NorthgateDbContext>(options => options.UseSqlite(connectionString));

            services.AddScoped<IQuotesRepository, QuotesRepository>();
            services.AddScoped<IPoliciesRepository, PoliciesRepository>();
            services.AddScoped<IReviewRulesRepository, ReviewRulesRepository>();
            services.AddScoped<ISequenceRepository, SequenceRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddSingleton<IJurisdictionCatalog>(_ => new JurisdictionCatalog(configuration));
            services.TryAddSingleton<IClock, SystemClock>();

            return services;
        }

        /// <summary>
        /// Applies pending migrations (creates the database, seed data and the append-only triggers) and
        /// validates the jurisdiction catalog, so configuration errors stop the API at startup.
        /// </summary>
        public static async Task InitializeInfrastructureAsync(this IServiceProvider serviceProvider)
        {
            _ = serviceProvider.GetRequiredService<IJurisdictionCatalog>();

            await using var scope = serviceProvider.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<NorthgateDbContext>();
            await context.Database.MigrateAsync();
        }
    }
}
