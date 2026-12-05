using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Infrastructure.Data.Configurations
{
    /// <summary>Append-only history tables (NFR1). UPDATE and DELETE are blocked by triggers in the migration.</summary>
    public class PolicyVersionConfiguration : IEntityTypeConfiguration<PolicyVersion>
    {
        public void Configure(EntityTypeBuilder<PolicyVersion> builder)
        {
            builder.HasKey(v => v.Id);
            builder.HasIndex(v => new { v.PolicyId, v.VersionNumber }).IsUnique();
            builder.Property(v => v.Type).HasConversion<string>().HasMaxLength(20);
            builder.Property(v => v.RecordedBy).HasMaxLength(100).IsRequired();
        }
    }

    public class PremiumMovementConfiguration : IEntityTypeConfiguration<PremiumMovement>
    {
        public void Configure(EntityTypeBuilder<PremiumMovement> builder)
        {
            builder.HasKey(m => m.Id);
            builder.HasIndex(m => m.PolicyId);
            builder.Property(m => m.Type).HasConversion<string>().HasMaxLength(20);
            builder.Property(m => m.RecordedBy).HasMaxLength(100).IsRequired();
            builder.Property(m => m.Reason).HasMaxLength(500).IsRequired();
        }
    }

    public class ReviewRuleVersionConfiguration : IEntityTypeConfiguration<ReviewRuleVersion>
    {
        public void Configure(EntityTypeBuilder<ReviewRuleVersion> builder)
        {
            builder.HasKey(r => r.Id);
            builder.HasIndex(r => r.Version).IsUnique();
            builder.Property(r => r.CreatedBy).HasMaxLength(100).IsRequired();
            builder.Property(r => r.Reason).HasMaxLength(500).IsRequired();
            builder.PrimitiveCollection(r => r.HighRiskBusinessTypes).ElementType().HasConversion<string>();
            builder.Ignore(r => r.Description);

            // BR-R2: version 1 seeded.
            builder.HasData(new
            {
                Id = 1,
                Version = 1,
                MaxInsuredValueWithoutReview = ReviewRuleVersion.InitialMaxInsuredValueWithoutReview,
                HighRiskMaxInsuredValueWithoutReview = ReviewRuleVersion.InitialHighRiskMaxInsuredValueWithoutReview,
                HighRiskBusinessTypes = new List<Domain.Entity.Enums.BusinessType>
                {
                    Domain.Entity.Enums.BusinessType.Restaurant,
                    Domain.Entity.Enums.BusinessType.Workshop
                },
                CreatedBy = "system",
                CreatedAtUtc = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc),
                Reason = "Initial rule"
            });
        }
    }

    public class SequenceConfiguration : IEntityTypeConfiguration<Sequence>
    {
        public void Configure(EntityTypeBuilder<Sequence> builder)
        {
            builder.HasKey(s => s.Name);
            builder.Property(s => s.Name).HasMaxLength(20);
            builder.HasData(new Sequence { Name = "Quote", Value = 0 }, new Sequence { Name = "Policy", Value = 0 });
        }
    }
}
