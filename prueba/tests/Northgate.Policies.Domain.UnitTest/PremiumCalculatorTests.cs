using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Entity.Rules;
using static Northgate.Policies.Domain.UnitTest.TestData;

namespace Northgate.Policies.Domain.UnitTest;

/// <summary>requirements.md BR-P, reference cases P-1 … P-11.</summary>
[TestClass]
public sealed class PremiumCalculatorTests
{
    [TestMethod]
    [DataRow("P-1", BusinessType.Office, "10000.00", "150.00")]
    [DataRow("P-2", BusinessType.Office, "100000.00", "150.00")]
    [DataRow("P-3", BusinessType.Office, "125000.00", "150.00")]
    [DataRow("P-4", BusinessType.Office, "125001.00", "150.01")]
    [DataRow("P-5", BusinessType.RetailShop, "200000.00", "420.00")]
    [DataRow("P-6", BusinessType.Restaurant, "123457.00", "419.76")]
    [DataRow("P-7", BusinessType.Workshop, "500000.00", "2250.00")]
    [DataRow("P-8", BusinessType.Workshop, "500001.00", "2475.01")]
    [DataRow("P-9", BusinessType.Restaurant, "600000.00", "2244.00")]
    [DataRow("P-10", BusinessType.Restaurant, "1000000.00", "3740.00")]
    [DataRow("P-11", BusinessType.Office, "2000000.00", "2640.00")]
    public void AnnualPremium_MatchesReferenceCase(string caseId, BusinessType type, string insuredValue, string expected)
    {
        var result = PremiumCalculator.Calculate(type, M(insuredValue));

        Assert.AreEqual(M(expected), result.AnnualPremium, caseId);
    }

    [TestMethod]
    public void LargeValueLoading_AppliesOnlyStrictlyAbove500000()
    {
        Assert.IsFalse(PremiumCalculator.Calculate(BusinessType.Workshop, 500_000m).LargeValueLoadingApplied);
        Assert.IsTrue(PremiumCalculator.Calculate(BusinessType.Workshop, 500_000.01m).LargeValueLoadingApplied);
    }

    [TestMethod]
    public void MinimumPremium_IsFlaggedOnlyWhenItRaisesThePremium()
    {
        Assert.IsTrue(PremiumCalculator.Calculate(BusinessType.Office, 100_000m).MinimumPremiumApplied, "P-2");
        Assert.IsFalse(PremiumCalculator.Calculate(BusinessType.Office, 125_000m).MinimumPremiumApplied, "P-3: exactly 150.00");
    }

    [TestMethod]
    public void Breakdown_ExposesTheRate()
    {
        var result = PremiumCalculator.Calculate(BusinessType.Restaurant, 600_000m);

        Assert.AreEqual(3.40m, result.RatePerThousand);
        Assert.IsTrue(result.LargeValueLoadingApplied);
        Assert.IsFalse(result.MinimumPremiumApplied);
    }

    [TestMethod]
    [DataRow("9999.99")]
    [DataRow("2000000.01")]
    [DataRow("50000.001")]
    public void InvalidInsuredValue_IsAValidationError(string insuredValue)
    {
        var ex = Assert.ThrowsExactly<DomainException>(() => PremiumCalculator.Calculate(BusinessType.Office, M(insuredValue)));

        Assert.AreEqual(ErrorCodes.ValidationFailed, ex.Code);
        Assert.AreEqual("insuredValue", ex.Field);
    }
}
