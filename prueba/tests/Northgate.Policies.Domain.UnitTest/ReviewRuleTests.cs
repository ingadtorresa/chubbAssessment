using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using static Northgate.Policies.Domain.UnitTest.TestData;

namespace Northgate.Policies.Domain.UnitTest;

/// <summary>requirements.md BR-R, cases R-1 … R-6.</summary>
[TestClass]
public sealed class ReviewRuleTests
{
    private const string AboveMax = "Insured value above 1,000,000.00";
    private const string RestaurantAbove = "Restaurant with insured value above 500,000.00";
    private const string WorkshopAbove = "Workshop with insured value above 500,000.00";

    [TestMethod]
    public void R1_Office1000000_NoReview() => AssertReasons(BusinessType.Office, "1000000.00");

    [TestMethod]
    public void R2_Office1000001_Review() => AssertReasons(BusinessType.Office, "1000001.00", AboveMax);

    [TestMethod]
    public void R3_Restaurant500000_NoReview() => AssertReasons(BusinessType.Restaurant, "500000.00");

    [TestMethod]
    public void R4_Restaurant500001_Review() => AssertReasons(BusinessType.Restaurant, "500001.00", RestaurantAbove);

    [TestMethod]
    public void R5_Workshop1200000_BothReasons() => AssertReasons(BusinessType.Workshop, "1200000.00", AboveMax, WorkshopAbove);

    [TestMethod]
    public void R6_RetailShop800000_NoReview() => AssertReasons(BusinessType.RetailShop, "800000.00");

    [TestMethod]
    public void Description_IsHumanReadable()
    {
        Assert.AreEqual(
            "Review is required when the insured value is above 1,000,000.00, or above 500,000.00 for Restaurant or Workshop.",
            RuleV1.Description);
    }

    [TestMethod]
    public void NextVersion_IsAppendOnly_AndKeepsWhoWhenWhy()
    {
        var v2 = RuleV1.CreateNextVersion(800_000m, new[] { BusinessType.Restaurant }, 400_000m, "ana", Utc(2026, 12, 7), "Tightened limits");

        Assert.AreEqual(2, v2.Version);
        Assert.AreEqual("ana", v2.CreatedBy);
        Assert.AreEqual("Tightened limits", v2.Reason);
        Assert.AreEqual(1, RuleV1.Version, "the previous version is not modified");
        Assert.AreEqual(1_000_000m, RuleV1.MaxInsuredValueWithoutReview);
    }

    [TestMethod]
    public void NextVersion_ValidatesThresholdsAndReason()
    {
        var ex = Assert.ThrowsExactly<DomainException>(() =>
            RuleV1.CreateNextVersion(5_000m, Array.Empty<BusinessType>(), 400_000m, "ana", Utc(2026, 12, 7), "x"));
        Assert.AreEqual("maxInsuredValueWithoutReview", ex.Field);

        ex = Assert.ThrowsExactly<DomainException>(() =>
            RuleV1.CreateNextVersion(800_000m, Array.Empty<BusinessType>(), 400_000m, "ana", Utc(2026, 12, 7), "  "));
        Assert.AreEqual("reason", ex.Field);
    }

    private static void AssertReasons(BusinessType type, string insuredValue, params string[] expected)
    {
        CollectionAssert.AreEqual(expected, RuleV1.Evaluate(type, M(insuredValue)).ToArray());
    }
}
