using Northgate.Policies.Domain.Entity.Enums;

namespace Northgate.Policies.Domain.Entity.Rules
{
    /// <summary>Rates per 1,000 of insured value (BR-P5) and display names.</summary>
    public static class BusinessTypes
    {
        public static decimal RatePerThousand(BusinessType type) => type switch
        {
            BusinessType.Office => 1.20m,
            BusinessType.RetailShop => 2.10m,
            BusinessType.Restaurant => 3.40m,
            BusinessType.Workshop => 4.50m,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown business type.")
        };

        public static string DisplayName(BusinessType type) => type switch
        {
            BusinessType.Office => "Office",
            BusinessType.RetailShop => "Retail shop",
            BusinessType.Restaurant => "Restaurant",
            BusinessType.Workshop => "Workshop",
            _ => type.ToString()
        };
    }
}
