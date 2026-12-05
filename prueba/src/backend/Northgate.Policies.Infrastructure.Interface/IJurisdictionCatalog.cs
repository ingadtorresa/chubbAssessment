using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Infrastructure.Interface
{
    /// <summary>Configured catalog of supported jurisdictions (A2).</summary>
    public interface IJurisdictionCatalog
    {
        IReadOnlyList<Jurisdiction> All { get; }

        Jurisdiction? Find(string code);
    }
}
