using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Northgate.Policies.Domain.Core;
using Northgate.Policies.Infrastructure.Repository;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Application.IntegrationTest;

/// <summary>
/// Real domain services + EF Core over an in-memory SQLite database created by the real migration
/// (seed data and append-only triggers included). One isolated database per instance.
/// </summary>
public sealed class DomainTestHost : IAsyncDisposable
{
    public static readonly Dictionary<string, string?> Settings = new()
    {
        ["Jurisdictions:0:Code"] = "ES",
        ["Jurisdictions:0:Name"] = "Spain",
        ["Jurisdictions:0:TimeZone"] = "Europe/Madrid",
        ["Jurisdictions:1:Code"] = "CO",
        ["Jurisdictions:1:Name"] = "Colombia",
        ["Jurisdictions:1:TimeZone"] = "America/Bogota",
    };

    private readonly SqliteConnection _keepAlive;

    private DomainTestHost(ServiceProvider provider, SqliteConnection keepAlive, FakeClock clock)
    {
        Provider = provider;
        _keepAlive = keepAlive;
        Clock = clock;
    }

    public ServiceProvider Provider { get; }

    public FakeClock Clock { get; }

    public static async Task<DomainTestHost> StartAsync(DateTime utcNow)
    {
        var connectionString = $"Data Source=northgate-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        var keepAlive = new SqliteConnection(connectionString);
        await keepAlive.OpenAsync();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(Settings)
            {
                ["ConnectionStrings:NorthgateConnection"] = connectionString
            })
            .Build();

        var clock = new FakeClock(utcNow);
        var services = new ServiceCollection();
        services.AddSingleton<IClock>(clock);
        services.AddInfrastructureServices(configuration);
        services.AddDomainServices();

        var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        await provider.InitializeInfrastructureAsync();
        return new DomainTestHost(provider, keepAlive, clock);
    }

    /// <summary>Runs <paramref name="action"/> in a new scope, like a separate HTTP request.</summary>
    public async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        await using var scope = Provider.CreateAsyncScope();
        return await action(scope.ServiceProvider);
    }

    public async ValueTask DisposeAsync()
    {
        await Provider.DisposeAsync();
        await _keepAlive.DisposeAsync();
    }
}
