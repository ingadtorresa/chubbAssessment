using Northgate.Policies.Domain.Entity.Rules;
using Northgate.Policies.Domain.Interface;
using Northgate.Policies.Infrastructure.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Domain.Core
{
    public class CatalogsDomain : ICatalogsDomain
    {
        private readonly IJurisdictionCatalog _jurisdictions;
        private readonly IClock _clock;

        public CatalogsDomain(IJurisdictionCatalog jurisdictions, IClock clock)
        {
            _jurisdictions = jurisdictions;
            _clock = clock;
        }

        public IReadOnlyList<JurisdictionToday> GetJurisdictions()
        {
            var now = _clock.UtcNow;
            return _jurisdictions.All
                .Select(j => new JurisdictionToday(j, BusinessCalendar.Today(now, j.TimeZone)))
                .ToList();
        }
    }
}
