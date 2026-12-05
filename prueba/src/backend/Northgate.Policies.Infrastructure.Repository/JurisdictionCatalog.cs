using Microsoft.Extensions.Configuration;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Rules;
using Northgate.Policies.Infrastructure.Interface;

namespace Northgate.Policies.Infrastructure.Repository
{
    /// <summary>
    /// Jurisdictions from configuration section "Jurisdictions" (A2). Validated when built: an empty catalog,
    /// a duplicated code or an unknown time zone stops the application at startup.
    /// </summary>
    public class JurisdictionCatalog : IJurisdictionCatalog
    {
        private readonly Dictionary<string, Jurisdiction> _byCode;

        public JurisdictionCatalog(IConfiguration configuration)
            : this(configuration.GetSection("Jurisdictions").Get<List<Jurisdiction>>() ?? new List<Jurisdiction>())
        {
        }

        public JurisdictionCatalog(IEnumerable<Jurisdiction> jurisdictions)
        {
            All = jurisdictions.ToList();
            if (All.Count == 0)
            {
                throw new InvalidOperationException("Configuration 'Jurisdictions' must contain at least one jurisdiction.");
            }

            _byCode = new Dictionary<string, Jurisdiction>(StringComparer.OrdinalIgnoreCase);
            foreach (var jurisdiction in All)
            {
                if (string.IsNullOrWhiteSpace(jurisdiction.Code) || !_byCode.TryAdd(jurisdiction.Code, jurisdiction))
                {
                    throw new InvalidOperationException($"Jurisdiction code '{jurisdiction.Code}' is empty or duplicated.");
                }

                try
                {
                    BusinessCalendar.Find(jurisdiction.TimeZone);
                }
                catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException or ArgumentException)
                {
                    throw new InvalidOperationException(
                        $"Jurisdiction '{jurisdiction.Code}' has an unknown time zone '{jurisdiction.TimeZone}'.", ex);
                }
            }
        }

        public IReadOnlyList<Jurisdiction> All { get; }

        public Jurisdiction? Find(string code) =>
            _byCode.TryGetValue(code?.Trim() ?? string.Empty, out var jurisdiction) ? jurisdiction : null;
    }
}
