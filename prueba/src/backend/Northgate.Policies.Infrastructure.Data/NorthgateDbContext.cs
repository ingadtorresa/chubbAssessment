using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Infrastructure.Data
{
    /// <summary>EF Core context backed by SQLite (decision D1).</summary>
    public class NorthgateDbContext : DbContext
    {
        public NorthgateDbContext(DbContextOptions<NorthgateDbContext> options)
            : base(options)
        {
        }

        public DbSet<Quote> Quotes => Set<Quote>();

        public DbSet<Policy> Policies => Set<Policy>();

        public DbSet<PolicyVersion> PolicyVersions => Set<PolicyVersion>();

        public DbSet<PremiumMovement> PremiumMovements => Set<PremiumMovement>();

        public DbSet<ReviewRuleVersion> ReviewRuleVersions => Set<ReviewRuleVersion>();

        public DbSet<Sequence> Sequences => Set<Sequence>();

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // SQLite has no UTC type: every DateTime in this model is UTC, so it is read back as UTC.
            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
            configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NorthgateDbContext).Assembly);
        }

        private sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
        {
            public UtcDateTimeConverter()
                : base(v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
            {
            }
        }

        private sealed class NullableUtcDateTimeConverter : ValueConverter<DateTime?, DateTime?>
        {
            public NullableUtcDateTimeConverter()
                : base(v => v.HasValue ? v.Value.ToUniversalTime() : v,
                       v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v)
            {
            }
        }
    }
}
