using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Infrastructure.Data.Configurations
{
    public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
    {
        public void Configure(EntityTypeBuilder<Quote> builder)
        {
            builder.HasKey(q => q.Id);
            builder.HasIndex(q => q.QuoteNumber).IsUnique();
            builder.HasIndex(q => q.CreatedAtUtc);

            builder.Property(q => q.QuoteNumber).HasMaxLength(20).IsRequired();
            builder.Property(q => q.BusinessName).HasMaxLength(200).IsRequired();
            builder.Property(q => q.BusinessType).HasConversion<string>().HasMaxLength(20);
            builder.Property(q => q.Jurisdiction).HasMaxLength(10).IsRequired();
            builder.Property(q => q.TimeZone).HasMaxLength(64).IsRequired();
            builder.Property(q => q.CreatedBy).HasMaxLength(100).IsRequired();
            builder.Property(q => q.ReviewDecision).HasConversion<string>().HasMaxLength(20);
            builder.Property(q => q.ReviewedBy).HasMaxLength(100);
            builder.Property(q => q.ReviewComment).HasMaxLength(500);
            builder.Property(q => q.PolicyNumber).HasMaxLength(20);
            builder.PrimitiveCollection(q => q.ReviewReasons);
            builder.Property(q => q.RowVersion).IsConcurrencyToken();
        }
    }
}
