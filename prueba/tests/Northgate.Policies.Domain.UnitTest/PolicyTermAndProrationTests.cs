using Northgate.Policies.Domain.Entity.Rules;
using static Northgate.Policies.Domain.UnitTest.TestData;

namespace Northgate.Policies.Domain.UnitTest;

/// <summary>requirements.md BR-T (T-1 … T-3) and BR-PR (PR-1 … PR-5).</summary>
[TestClass]
public sealed class PolicyTermAndProrationTests
{
    [TestMethod]
    [DataRow("T-1", 2027, 1, 15, 2028, 1, 14, 365)]
    [DataRow("T-2", 2027, 3, 15, 2028, 3, 14, 366)]
    [DataRow("T-3", 2028, 2, 29, 2029, 2, 27, 365)]
    public void Term_EndsTheDayBeforeTheSameDateOneYearLater(string caseId, int sy, int sm, int sd, int ey, int em, int ed, int days)
    {
        var term = PolicyTerm.FromStartDate(Date(sy, sm, sd));

        Assert.AreEqual(Date(ey, em, ed), term.EndDate, caseId);
        Assert.AreEqual(days, term.Days, caseId);
    }

    [TestMethod]
    public void DaysRemaining_CountsTheEffectiveDay()
    {
        var term = PolicyTerm.FromStartDate(Date(2027, 1, 1));

        Assert.AreEqual(365, term.DaysRemainingFrom(Date(2027, 1, 1)));
        Assert.AreEqual(183, term.DaysRemainingFrom(Date(2027, 7, 2)));
        Assert.AreEqual(1, term.DaysRemainingFrom(Date(2027, 12, 31)));
    }

    [TestMethod]
    [DataRow("PR-1", "500", 183, "250.68")]
    [DataRow("PR-2", "-200", 183, "-100.27")]
    [DataRow("PR-3", "1000", 183, "501.37")]
    [DataRow("PR-4", "1000", 365, "1000.00")]
    [DataRow("PR-5", "1000", 1, "2.74")]
    public void Prorate_RoundsOnceHalfAwayFromZero(string caseId, string annual, int daysRemaining, string expected)
    {
        Assert.AreEqual(M(expected), Proration.Prorate(M(annual), daysRemaining, 365), caseId);
    }

    [TestMethod]
    public void Prorate_MidpointRoundsAwayFromZero()
    {
        // 1.825 × 1 ÷ 1 = 1.825 → 1.83 ; −1.825 → −1.83
        Assert.AreEqual(1.83m, Proration.Prorate(1.825m, 1, 1));
        Assert.AreEqual(-1.83m, Proration.Prorate(-1.825m, 1, 1));
    }
}
