using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Northgate.Policies.Infrastructure.Data;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Application.IntegrationTest;

/// <summary>
/// The real API (Program.cs) in memory, with an isolated in-memory SQLite database created by the real
/// migration and a controllable clock. "Today" starts at 2026-12-05 in Madrid.
/// </summary>
public sealed class NorthgateApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString = $"Data Source=api-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
    private readonly SqliteConnection _keepAlive;

    public NorthgateApiFactory()
    {
        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();
    }

    public FakeClock Clock { get; } = new(new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(Clock);

            services.RemoveAll<DbContextOptions<NorthgateDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<NorthgateDbContext>>();
            services.AddDbContext<NorthgateDbContext>(options => options.UseSqlite(_connectionString));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _keepAlive.Dispose();
        }
    }
}
