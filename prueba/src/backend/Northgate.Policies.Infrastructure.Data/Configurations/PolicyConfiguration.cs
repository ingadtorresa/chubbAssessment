using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Infrastructure.Data.Configurations
{
    public class PolicyConfiguration : IEntityTypeConfiguration<Policy>
    {
        public void Configure(EntityTypeBuilder<Policy> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasIndex(p => p.PolicyNumber).IsUnique();
            builder.HasIndex(p => p.IssuedAtUtc);

            // R02: a quote becomes at most one policy, also under concurrent requests.
            builder.HasIndex(p => p.QuoteId).IsUnique();
            builder.HasOne<Quote>().WithMany().HasForeignKey(p => p.QuoteId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(p => p.PolicyNumber).HasMaxLength(20).IsRequired();
            builder.Property(p => p.QuoteNumber).HasMaxLength(20).IsRequired();
            builder.Property(p => p.BusinessName).HasMaxLength(200).IsRequired();
            builder.Property(p => p.BusinessType).HasConversion<string>().HasMaxLength(20);
            builder.Property(p => p.Jurisdiction).HasMaxLength(10).IsRequired();
            builder.Property(p => p.TimeZone).HasMaxLength(64).IsRequired();
            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(p => p.IssuedBy).HasMaxLength(100).IsRequired();
            builder.Property(p => p.RowVersion).IsConcurrencyToken();

            builder.Ignore(p => p.Term);
            builder.Ignore(p => p.CurrentVersion);
            builder.Ignore(p => p.CurrentInsuredValue);
            builder.Ignore(p => p.PremiumInForce);
            builder.Ignore(p => p.NetPremium);

            builder.HasMany(p => p.Versions).WithOne().HasForeignKey(v => v.PolicyId).OnDelete(DeleteBehavior.Restrict);
            builder.Navigation(p => p.Versions).UsePropertyAccessMode(PropertyAccessMode.Field).HasField("_versions");

            builder.HasMany(p => p.Movements).WithOne().HasForeignKey(m => m.PolicyId).OnDelete(DeleteBehavior.Restrict);
            builder.Navigation(p => p.Movements).UsePropertyAccessMode(PropertyAccessMode.Field).HasField("_movements");
        }
    }
}
