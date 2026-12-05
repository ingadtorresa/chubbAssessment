using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Domain.Interface
{
    public sealed record JurisdictionToday(Jurisdiction Jurisdiction, DateOnly Today);

    public interface ICatalogsDomain
    {
        /// <summary>Supported jurisdictions with today's date in each one (A2, A4).</summary>
        IReadOnlyList<JurisdictionToday> GetJurisdictions();
    }
}
