using Microsoft.Extensions.DependencyInjection;
using Northgate.Policies.Domain.Interface;

namespace Northgate.Policies.Domain.Core
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<IQuotesDomain, QuotesDomain>();
            services.AddScoped<IPoliciesDomain, PoliciesDomain>();
            services.AddScoped<IReviewRuleDomain, ReviewRuleDomain>();
            services.AddScoped<ICatalogsDomain, CatalogsDomain>();

            return services;
        }
    }
}
