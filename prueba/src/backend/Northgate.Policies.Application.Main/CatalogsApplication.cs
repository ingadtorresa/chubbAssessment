using Northgate.Policies.Application.DTO;
using Northgate.Policies.Application.Interface;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Rules;
using Northgate.Policies.Domain.Interface;

namespace Northgate.Policies.Application.Main
{
    public class CatalogsApplication : ICatalogsApplication
    {
        private readonly ICatalogsDomain _catalogsDomain;

        public CatalogsApplication(ICatalogsDomain catalogsDomain)
        {
            _catalogsDomain = catalogsDomain;
        }

        public CatalogsDto Get() => new()
        {
            BusinessTypes = Enum.GetValues<BusinessType>()
                .Select(t => new BusinessTypeDto
                {
                    Code = t.ToString(),
                    Name = BusinessTypes.DisplayName(t),
                    RatePerThousand = BusinessTypes.RatePerThousand(t)
                })
                .ToList(),
            Jurisdictions = _catalogsDomain.GetJurisdictions()
                .Select(j => new JurisdictionDto
                {
                    Code = j.Jurisdiction.Code,
                    Name = j.Jurisdiction.Name,
                    TimeZone = j.Jurisdiction.TimeZone,
                    Today = j.Today
                })
                .ToList(),
            Limits = new LimitsDto
            {
                MinInsuredValue = PremiumCalculator.MinInsuredValue,
                MaxInsuredValue = PremiumCalculator.MaxInsuredValue,
                MaxStartDateDaysAhead = Quote.MaxStartDateDaysAhead,
                QuoteValidityDays = Quote.ValidityDays,
                MinimumAnnualPremium = PremiumCalculator.MinimumAnnualPremium,
                LargeValueThreshold = PremiumCalculator.LargeValueThreshold,
                LargeValueLoadingPercent = PremiumCalculator.LargeValueLoadingPercent
            }
        };
    }
}
