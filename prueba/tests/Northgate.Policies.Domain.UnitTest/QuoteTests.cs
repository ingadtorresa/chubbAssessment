using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using static Northgate.Policies.Domain.UnitTest.TestData;

namespace Northgate.Policies.Domain.UnitTest;

/// <summary>R01, R02 and R07 rules on the quote.</summary>
[TestClass]
public sealed class QuoteTests
{
    [TestMethod]
    public void AC01_1_Create_SetsPremiumTermValidityAndReview()
    {
        var quote = NewQuote(BusinessType.Restaurant, 600_000m, Date(2026, 12, 15));

        Assert.AreEqual(2244.00m, quote.AnnualPremium);
        Assert.AreEqual(Date(2027, 12, 14), quote.EndDate);
        Assert.AreEqual(Date(2026, 12, 5), quote.CreatedOn);
        Assert.AreEqual(Date(2027, 1, 4), quote.ValidUntil);
        Assert.AreEqual(Utc(2027, 1, 4, 23), quote.ExpiresAtUtc, "00:00 Madrid on 2027-01-05");
        Assert.AreEqual("ES", quote.Jurisdiction);
        Assert.AreEqual("Europe/Madrid", quote.TimeZone);
        Assert.IsTrue(quote.RequiresReview);
        CollectionAssert.AreEqual(new[] { "Restaurant with insured value above 500,000.00" }, quote.ReviewReasons);
        Assert.AreEqual(1, quote.ReviewRuleVersion);
        Assert.AreEqual(QuoteStatus.PendingReview, quote.GetStatus(Utc(2026, 12, 5)));
    }

    [TestMethod]
    public void AC01_3_BusinessName_IsTrimmedAndBetween2And200()
    {
        Quote Create(string name) =>
            Quote.Create("Q-1", name, BusinessType.Office, 50_000m, Date(2026, 12, 15), Spain, "maria", Utc(2026, 12, 5), RuleV1);

        Assert.AreEqual("businessName", Assert.ThrowsExactly<DomainException>(() => Create(" A ")).Field);
        Assert.AreEqual("businessName", Assert.ThrowsExactly<DomainException>(() => Create(new string('x', 201))).Field);
        Assert.AreEqual("Ab", Create("  Ab  ").BusinessName);
    }

    [TestMethod]
    [DataRow(2026, 12, 5, true)]
    [DataRow(2027, 2, 3, true)]
    [DataRow(2026, 12, 4, false)]
    [DataRow(2027, 2, 4, false)]
    public void AC01_6_StartDate_IsTodayUpTo60DaysAhead(int y, int m, int d, bool accepted)
    {
        void Create() => NewQuote(startDate: Date(y, m, d));

        if (accepted)
        {
            Create();
        }
        else
        {
            Assert.AreEqual("startDate", Assert.ThrowsExactly<DomainException>(Create).Field);
        }
    }

    [TestMethod]
    public void AC01_7_StartDateWindow_UsesTheJurisdictionTimeZone()
    {
        var at = Utc(2026, 12, 6, 0, 30); // ES: 2026-12-06 ; CO: 2026-12-05

        Assert.ThrowsExactly<DomainException>(() => NewQuote(startDate: Date(2026, 12, 5), jurisdiction: Spain, createdAtUtc: at));
        var colombian = NewQuote(startDate: Date(2026, 12, 5), jurisdiction: Colombia, createdAtUtc: at);

        Assert.AreEqual(Date(2026, 12, 5), colombian.CreatedOn);
        Assert.AreEqual(Date(2027, 1, 4), colombian.ValidUntil);
    }

    [TestMethod]
    public void AC02_3_Quote_CanBeIssuedOnTheLastValidDay_AndExpiresAfter()
    {
        var quote = NewQuote(startDate: Date(2027, 1, 30));

        quote.EnsureCanBeIssued(Utc(2027, 1, 4));
        Assert.AreEqual(QuoteStatus.Expired, quote.GetStatus(Utc(2027, 1, 5)));
        AssertCode(ErrorCodes.QuoteExpired, () => quote.EnsureCanBeIssued(Utc(2027, 1, 5)));
    }

    [TestMethod]
    public void AC02_4_Quote_BecomesAtMostOnePolicy()
    {
        var quote = NewQuote();
        Policy.IssueFrom(quote, "NGC-2026-000001", "maria", Utc(2026, 12, 6));

        Assert.AreEqual(QuoteStatus.Issued, quote.GetStatus(Utc(2026, 12, 6)));
        AssertCode(ErrorCodes.QuoteAlreadyIssued, () => Policy.IssueFrom(quote, "NGC-2026-000002", "maria", Utc(2026, 12, 6)));
    }

    [TestMethod]
    public void AC02_5_StartDateInThePast_CannotBeIssued()
    {
        var quote = NewQuote(startDate: Date(2026, 12, 5));

        AssertCode(ErrorCodes.QuoteStartDateInPast, () => quote.EnsureCanBeIssued(Utc(2026, 12, 6)));
    }

    [TestMethod]
    public void AC02_6_PendingOrRejectedQuotes_CannotBeIssued()
    {
        var pending = NewQuote(BusinessType.Restaurant, 600_000m);
        AssertCode(ErrorCodes.QuoteReviewPending, () => pending.EnsureCanBeIssued(Utc(2026, 12, 6)));

        pending.Reject("juan", "Too risky", Utc(2026, 12, 6));
        Assert.AreEqual(QuoteStatus.Rejected, pending.GetStatus(Utc(2026, 12, 6)));
        AssertCode(ErrorCodes.QuoteRejected, () => pending.EnsureCanBeIssued(Utc(2026, 12, 6)));
    }

    [TestMethod]
    public void AC07_3_Approve_RecordsWhoWhenWhy_AndEnablesIssue()
    {
        var quote = NewQuote(BusinessType.Restaurant, 600_000m);

        quote.Approve(" juan ", "Premises inspected.", Utc(2026, 12, 6));

        Assert.AreEqual(ReviewDecision.Approved, quote.ReviewDecision);
        Assert.AreEqual("juan", quote.ReviewedBy);
        Assert.AreEqual(Utc(2026, 12, 6), quote.ReviewedAtUtc);
        Assert.AreEqual("Premises inspected.", quote.ReviewComment);
        Assert.AreEqual(QuoteStatus.ReadyToIssue, quote.GetStatus(Utc(2026, 12, 6)));
    }

    [TestMethod]
    public void AC07_4_FourEyes_ReviewerMustDifferFromCreator()
    {
        var quote = NewQuote(BusinessType.Restaurant, 600_000m, createdBy: "Maria");

        AssertCode(ErrorCodes.ReviewerMustDifferFromCreator, () => quote.Approve(" maria ", "ok", Utc(2026, 12, 6)));
    }

    [TestMethod]
    public void AC07_5_ReviewPreconditions()
    {
        var noReview = NewQuote(BusinessType.Office, 50_000m);
        AssertCode(ErrorCodes.QuoteReviewNotRequired, () => noReview.Approve("juan", "ok", Utc(2026, 12, 6)));

        var decided = NewQuote(BusinessType.Restaurant, 600_000m);
        decided.Approve("juan", "ok", Utc(2026, 12, 6));
        AssertCode(ErrorCodes.QuoteAlreadyReviewed, () => decided.Reject("ana", "no", Utc(2026, 12, 6)));

        var expired = NewQuote(BusinessType.Restaurant, 600_000m);
        AssertCode(ErrorCodes.QuoteExpired, () => expired.Approve("juan", "ok", Utc(2027, 1, 5)));

        var noComment = NewQuote(BusinessType.Restaurant, 600_000m);
        Assert.AreEqual("comment", Assert.ThrowsExactly<DomainException>(() => noComment.Approve("juan", " ", Utc(2026, 12, 6))).Field);
    }

    [TestMethod]
    public void A9_ExistingQuotes_KeepTheRuleVersionTheyWereEvaluatedWith()
    {
        var v2 = RuleV1.CreateNextVersion(300_000m, Array.Empty<BusinessType>(), 300_000m, "ana", Utc(2026, 12, 5), "Stricter");
        var before = NewQuote(BusinessType.Office, 400_000m);
        var after = Quote.Create("Q-2", "Shop", BusinessType.Office, 400_000m, Date(2026, 12, 15), Spain, "maria", Utc(2026, 12, 5), v2);

        Assert.IsFalse(before.RequiresReview);
        Assert.AreEqual(1, before.ReviewRuleVersion);
        Assert.IsTrue(after.RequiresReview);
        Assert.AreEqual(2, after.ReviewRuleVersion);
    }

    private static void AssertCode(string expectedCode, Action action) =>
        Assert.AreEqual(expectedCode, Assert.ThrowsExactly<DomainException>(action).Code);
}
