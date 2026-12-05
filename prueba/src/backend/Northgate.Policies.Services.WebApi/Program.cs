using Northgate.Policies.Application.Main;
using Northgate.Policies.Domain.Core;
using Northgate.Policies.Infrastructure.Repository;
using Northgate.Policies.Services.WebApi.Modules.Cors;
using Northgate.Policies.Services.WebApi.Modules.ErrorHandling;
using Northgate.Policies.Services.WebApi.Modules.Swagger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDomainServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

builder.Services.AddErrorHandling();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddSwagger();

var app = builder.Build();

// Creates/migrates the SQLite database and validates the jurisdiction catalog before serving requests.
await app.Services.InitializeInfrastructureAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseCors(CorsExtensions.FrontendPolicy);

app.MapControllers();

app.Run();

/// <summary>Exposed so integration tests can host the API with WebApplicationFactory.</summary>
public partial class Program { }
