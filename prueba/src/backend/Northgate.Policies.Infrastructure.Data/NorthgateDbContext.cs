using Microsoft.EntityFrameworkCore;

namespace Northgate.Policies.Infrastructure.Data
{
    /// <summary>
    /// EF Core context backed by SQLite. Entity sets and configurations are added
    /// together with the domain model, following the specification.
    /// </summary>
    public class NorthgateDbContext : DbContext
    {
        public NorthgateDbContext(DbContextOptions<NorthgateDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NorthgateDbContext).Assembly);
        }
    }
}
