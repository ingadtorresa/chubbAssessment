using AutoMapper;
using Northgate.Policies.Application.DTO;
using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Application.Main.Commons
{
    /// <summary>
    /// Entity → DTO mappings. Derived statuses depend on "now", so they are set by the application services
    /// after mapping (<c>Status</c> is ignored here).
    /// </summary>
    public class MappingsProfile : Profile
    {
        public MappingsProfile()
        {
            CreateMap<Quote, QuoteDto>()
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.Rating, o => o.MapFrom(s => new RatingDto
                {
                    RatePerThousand = s.RatePerThousand,
                    LargeValueLoadingApplied = s.LargeValueLoadingApplied,
                    MinimumPremiumApplied = s.MinimumPremiumApplied
                }))
                .ForMember(d => d.Review, o => o.MapFrom(s => s.ReviewDecision == null
                    ? null
                    : new ReviewDto
                    {
                        Decision = s.ReviewDecision.Value.ToString(),
                        DecidedBy = s.ReviewedBy!,
                        DecidedAtUtc = s.ReviewedAtUtc!.Value,
                        Comment = s.ReviewComment!
                    }));

            CreateMap<Quote, QuoteSummaryDto>()
                .ForMember(d => d.Status, o => o.Ignore());

            CreateMap<PolicyVersion, PolicyVersionDto>();
            CreateMap<PremiumMovement, PremiumMovementDto>();

            CreateMap<Policy, PolicyDetailDto>()
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.TermDays, o => o.MapFrom(s => s.Term.Days))
                .ForMember(d => d.Versions, o => o.MapFrom(s => s.Versions.OrderBy(v => v.VersionNumber)))
                .ForMember(d => d.Movements, o => o.MapFrom(s => s.Movements.OrderBy(m => m.RecordedAtUtc).ThenBy(m => m.Id)));

            CreateMap<Policy, PolicySummaryDto>()
                .ForMember(d => d.Status, o => o.Ignore());

            CreateMap<ReviewRuleVersion, ReviewRuleDto>()
                .ForMember(d => d.HighRiskBusinessTypes, o => o.MapFrom(s => s.HighRiskBusinessTypes.Select(t => t.ToString())));
        }
    }
}
