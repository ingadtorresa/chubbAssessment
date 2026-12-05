using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Northgate.Policies.Application.Interface;
using Northgate.Policies.Application.Validator;

namespace Northgate.Policies.Application.Main
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IQuotesApplication, QuotesApplication>();
            services.AddScoped<IPoliciesApplication, PoliciesApplication>();
            services.AddScoped<IReviewRuleApplication, ReviewRuleApplication>();
            services.AddScoped<ICatalogsApplication, CatalogsApplication>();

            services.AddValidatorsFromAssemblyContaining<CreateQuoteRequestValidator>();
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
