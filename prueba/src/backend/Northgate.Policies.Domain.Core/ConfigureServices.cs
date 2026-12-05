using Microsoft.Extensions.DependencyInjection;

namespace Northgate.Policies.Domain.Core
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            return services;
        }
    }
}
