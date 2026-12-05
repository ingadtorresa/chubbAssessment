using Microsoft.OpenApi;
using Northgate.Policies.Services.WebApi.Modules.Agent;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Northgate.Policies.Services.WebApi.Modules.Swagger
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Northgate Cover - Small Business Policies API",
                    Version = "v1",
                    Description =
                        "Quotes, review, issue, endorsements, cancellations and search of small business policies. " +
                        "Every error is an RFC 9457 ProblemDetails (application/problem+json) with a stable `code` and a " +
                        "`traceId`; see prueba/especificacion/api-contract.md for the error catalog. Write operations " +
                        "require the `X-Agent-Name` header (who did it, NFR1)."
                });

                // XML comments of the API and of the DTOs (summaries and examples).
                foreach (var xml in Directory.GetFiles(AppContext.BaseDirectory, "Northgate.Policies.*.xml"))
                {
                    c.IncludeXmlComments(xml, includeControllerXmlComments: true);
                }

                c.OperationFilter<AgentHeaderOperationFilter>();
            });

            return services;
        }

        public static WebApplication UseSwaggerDocumentation(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                c.RoutePrefix = "swagger";
                c.DocumentTitle = "Northgate Cover API";
                c.DisplayRequestDuration();
                c.EnableDeepLinking();
            });

            return app;
        }
    }

    /// <summary>Marks the X-Agent-Name header as required and explains it on every write operation.</summary>
    internal sealed class AgentHeaderOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.Parameters is null)
            {
                return;
            }

            foreach (var parameter in operation.Parameters.OfType<OpenApiParameter>()
                         .Where(p => p.In == ParameterLocation.Header && p.Name == AgentName.Header))
            {
                parameter.Required = true;
                parameter.Description = "Name of the agent performing the action (1-100 characters). " +
                    "Recorded as 'who' for traceability. Missing or blank: 400 AGENT_NAME_REQUIRED.";
            }
        }
    }
}
