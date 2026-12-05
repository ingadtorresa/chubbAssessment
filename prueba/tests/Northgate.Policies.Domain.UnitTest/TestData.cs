using System.Globalization;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;

namespace Northgate.Policies.Domain.UnitTest;

/// <summary>Shared fixtures. Unless stated otherwise: jurisdiction ES and "today" = 2026-12-05 (requirements.md).</summary>
internal static class TestData
{
    public static readonly Jurisdiction Spain = new("ES", "Spain", "Europe/Madrid");
    public static readonly Jurisdiction Colombia = new("CO", "Colombia", "America/Bogota");

    public static readonly ReviewRuleVersion RuleV1 = ReviewRuleVersion.Initial(Utc(2026, 12, 1));

    /// <summary>A UTC instant at 10:00Z, which is the same calendar date in Madrid and in Bogota.</summary>
    public static DateTime Utc(int year, int month, int day, int hour = 10, int minute = 0) =>
        new(year, month, day, hour, minute, 0, DateTimeKind.Utc);

    public static DateOnly Date(int year, int month, int day) => new(year, month, day);

    public static decimal M(string amount) => decimal.Parse(amount, CultureInfo.InvariantCulture);

    public static Quote NewQuote(
        BusinessType type = BusinessType.Office,
        decimal insuredValue = 200_000m,
        DateOnly? startDate = null,
        Jurisdiction? jurisdiction = null,
        string createdBy = "maria",
        DateTime? createdAtUtc = null,
        string number = "Q-000001") =>
        Quote.Create(number, "La Bella Restaurant", type, insuredValue, startDate ?? Date(2026, 12, 15),
            jurisdiction ?? Spain, createdBy, createdAtUtc ?? Utc(2026, 12, 5), RuleV1);

    /// <summary>Issues a policy from a quote created on 2026-12-05, approving it first when required.</summary>
    public static Policy NewPolicy(
        BusinessType type,
        decimal insuredValue,
        DateOnly startDate,
        DateTime? issuedAtUtc = null)
    {
        var quote = NewQuote(type, insuredValue, startDate);
        if (quote.RequiresReview)
        {
            quote.Approve("juan", "Approved for test", Utc(2026, 12, 6));
        }

        return Policy.IssueFrom(quote, "NGC-2026-000001", "maria", issuedAtUtc ?? Utc(2026, 12, 10));
    }

    /// <summary>
    /// Policy 2027-01-01 → 2027-12-31 (365 days) with premium in force 1,000.00, as in requirements.md BR-PR.
    /// Workshop 222,222.22 → 999.99999 → ceiling 1,000.00.
    /// </summary>
    public static Policy ThousandEuroPolicy() => NewPolicy(BusinessType.Workshop, 222_222.22m, Date(2027, 1, 1));
}
