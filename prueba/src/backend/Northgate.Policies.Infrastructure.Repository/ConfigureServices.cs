using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Northgate.Policies.Infrastructure.Data;

namespace Northgate.Policies.Infrastructure.Repository
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("NorthgateConnection")
                ?? throw new InvalidOperationException("Connection string 'NorthgateConnection' is not configured.");

            services.AddDbContext<NorthgateDbContext>(options => options.UseSqlite(connectionString));

            return services;
        }
    }
}
