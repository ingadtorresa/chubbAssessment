namespace Northgate.Policies.Services.WebApi.Modules.Cors
{
    public static class CorsExtensions
    {
        public const string FrontendPolicy = "Frontend";

        /// <summary>Allows the Angular application (origins from "Cors:AllowedOrigins").</summary>
        public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
        {
            var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

            services.AddCors(options => options.AddPolicy(FrontendPolicy, policy => policy
                .WithOrigins(origins)
                .AllowAnyMethod()
                .WithHeaders("Content-Type", "X-Agent-Name")
                .WithExposedHeaders("Location")));

            return services;
        }
    }
}
