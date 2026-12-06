using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using static Northgate.Policies.Domain.UnitTest.TestData;

namespace Northgate.Policies.Domain.UnitTest;

/// <summary>R02 (issue), R03 (endorsement), R04 (cancellation) and R05 (history) on the policy.</summary>
[TestClass]
public sealed class PolicyTests
{
    [TestMethod]
    public void AC02_1_Issue_TakesTheQuotePremium_AndRecordsVersionAndMovement()
    {
        var quote = NewQuote(BusinessType.Restaurant, 123_457m, Date(2026, 12, 15));

        var policy = Policy.IssueFrom(quote, "NGC-2026-000001", "maria", Utc(2026, 12, 6));

        Assert.AreEqual("NGC-2026-000001", policy.PolicyNumber);
        Assert.AreEqual(PolicyStatus.Active, policy.GetStatus(Utc(2026, 12, 6)));
        Assert.AreEqual(419.76m, policy.PremiumInForce);
        Assert.AreEqual(Date(2027, 12, 14), policy.EndDate);
        Assert.AreEqual("ES", policy.Jurisdiction);

        var version = policy.Versions.Single();
        Assert.AreEqual(1, version.VersionNumber);
        Assert.AreEqual(VersionType.Issue, version.Type);
        Assert.AreEqual(123_457m, version.InsuredValue);

        var movement = policy.Movements.Single();
        Assert.AreEqual(MovementType.Issue, movement.Type);
        Assert.AreEqual(419.76m, movement.Amount);
        Assert.AreEqual(Date(2026, 12, 15), movement.EffectiveDate);
        Assert.AreEqual("maria", movement.RecordedBy);
        Assert.AreEqual(Utc(2026, 12, 6), movement.RecordedAtUtc);
        Assert.AreEqual("Issued from quote Q-000001", movement.Reason);
        Assert.AreEqual("NGC-2026-000001", quote.PolicyNumber);
    }

    [TestMethod]
    public void A6_PolicyWithFutureStart_IsActive()
    {
        var policy = ThousandEuroPolicy();

        Assert.AreEqual(PolicyStatus.Active, policy.GetStatus(Utc(2026, 12, 10)));
    }

    [TestMethod]
    public void D12_Policy_ExpiresAtMidnightOfItsJurisdiction()
    {
        var policy = ThousandEuroPolicy(); // ends 2027-12-31, Madrid (UTC+1 in winter)

        Assert.AreEqual(Utc(2027, 12, 31, 23), policy.ExpiresAtUtc);
        Assert.AreEqual(PolicyStatus.Active, policy.GetStatus(Utc(2027, 12, 31, 22, 59)));
        Assert.AreEqual(PolicyStatus.Expired, policy.GetStatus(Utc(2027, 12, 31, 23)));
    }

    [TestMethod]
    public void PR1_EndorsementIncrease_ChargesProratedPremium()
    {
        var policy = ThousandEuroPolicy();

        // Workshop 333,333.33 → 1,500.00
        var movement = policy.Endorse(333_333.33m, Date(2027, 7, 2), "More machinery", "maria", Utc(2027, 6, 1), RuleV1);

        Assert.AreEqual(250.68m, movement.Amount);
        Assert.AreEqual(MovementType.Endorsement, movement.Type);
        Assert.AreEqual(2, movement.PolicyVersion);
        Assert.AreEqual(1500.00m, policy.PremiumInForce);
        Assert.AreEqual(333_333.33m, policy.CurrentInsuredValue);
    }

    [TestMethod]
    public void PR2_EndorsementDecrease_ReturnsProratedPremium()
    {
        var policy = ThousandEuroPolicy();

        // Workshop 177,777.77 → 800.00
        var movement = policy.Endorse(177_777.77m, Date(2027, 7, 2), "Sold equipment", "maria", Utc(2027, 6, 1), RuleV1);

        Assert.AreEqual(-100.27m, movement.Amount);
        Assert.AreEqual(800.00m, policy.PremiumInForce);
    }

    [TestMethod]
    [DataRow("PR-3", 2027, 7, 2, "-501.37")]
    [DataRow("PR-4", 2027, 1, 1, "-1000.00")]
    [DataRow("PR-5", 2027, 12, 31, "-2.74")]
    public void Cancellation_RefundsProratedPremiumInForce(string caseId, int y, int m, int d, string expected)
    {
        var policy = ThousandEuroPolicy();
        var effective = Date(y, m, d);
        var now = Utc(2026, 12, 10) > Utc(y, m, d) ? Utc(y, m, d) : Utc(2026, 12, 10);

        var movement = policy.Cancel(effective, "Business closed", "maria", now);

        Assert.AreEqual(M(expected), movement.Amount, caseId);
        Assert.AreEqual(MovementType.Cancellation, movement.Type);
        Assert.AreEqual(PolicyStatus.Cancelled, policy.GetStatus(now));
        Assert.AreEqual(effective, policy.CancellationEffectiveDate);
    }

    [TestMethod]
    public void PR6_AndAC05_4_CancellationAfterEndorsement_UsesThePremiumInForce()
    {
        var policy = ThousandEuroPolicy();
        policy.Endorse(333_333.33m, Date(2027, 7, 2), "More machinery", "maria", Utc(2027, 6, 1), RuleV1);

        var refund = policy.Cancel(Date(2027, 10, 1), "Business closed", "juan", Utc(2027, 9, 15));

        Assert.AreEqual(-378.08m, refund.Amount);
        Assert.HasCount(2, policy.Versions);
        CollectionAssert.AreEqual(new[] { 1000.00m, 250.68m, -378.08m }, policy.Movements.Select(x => x.Amount).ToArray());
        Assert.AreEqual(1500.00m, policy.PremiumInForce);
        Assert.AreEqual(872.60m, policy.NetPremium);
        Assert.AreEqual("juan", refund.RecordedBy);
        Assert.AreEqual("Business closed", refund.Reason);
    }

    [TestMethod]
    public void AC03_3_EffectiveDateInThePast_IsRejected()
    {
        var policy = ThousandEuroPolicy();

        AssertCode(ErrorCodes.EffectiveDateInPast, () =>
            policy.Endorse(300_000m, Date(2027, 5, 31), "x", "maria", Utc(2027, 6, 1), RuleV1));
        AssertCode(ErrorCodes.EffectiveDateInPast, () =>
            policy.Cancel(Date(2027, 5, 31), "x", "maria", Utc(2027, 6, 1)));
    }

    [TestMethod]
    public void AC03_4_EffectiveDateOutsideTheTerm_IsRejected()
    {
        var policy = ThousandEuroPolicy();

        AssertCode(ErrorCodes.EffectiveDateOutsideTerm, () =>
            policy.Endorse(300_000m, Date(2026, 12, 31), "x", "maria", Utc(2026, 12, 10), RuleV1));
        AssertCode(ErrorCodes.EffectiveDateOutsideTerm, () =>
            policy.Cancel(Date(2028, 1, 1), "x", "maria", Utc(2026, 12, 10)));
    }

    [TestMethod]
    public void AC03_5_EffectiveDateBeforeTheLastChange_IsRejected_SameDateAllowed()
    {
        var policy = ThousandEuroPolicy();
        policy.Endorse(300_000m, Date(2027, 7, 2), "first", "maria", Utc(2027, 6, 1), RuleV1);

        AssertCode(ErrorCodes.EffectiveDateBeforeLastChange, () =>
            policy.Endorse(250_000m, Date(2027, 7, 1), "x", "maria", Utc(2027, 6, 1), RuleV1));
        AssertCode(ErrorCodes.EffectiveDateBeforeLastChange, () =>
            policy.Cancel(Date(2027, 7, 1), "x", "maria", Utc(2027, 6, 1)));

        policy.Endorse(250_000m, Date(2027, 7, 2), "same day", "maria", Utc(2027, 6, 1), RuleV1);
        Assert.HasCount(3, policy.Versions);
    }

    [TestMethod]
    public void AC03_6_UnchangedInsuredValue_IsRejected()
    {
        var policy = ThousandEuroPolicy();

        AssertCode(ErrorCodes.InsuredValueUnchanged, () =>
            policy.Endorse(222_222.22m, Date(2027, 7, 2), "x", "maria", Utc(2027, 6, 1), RuleV1));
    }

    [TestMethod]
    public void AC03_8_SamePremium_RecordsAZeroMovement()
    {
        var policy = NewPolicy(BusinessType.Office, 50_000m, Date(2027, 1, 1));

        var movement = policy.Endorse(60_000m, Date(2027, 7, 2), "Small extension", "maria", Utc(2027, 6, 1), RuleV1);

        Assert.AreEqual(0.00m, movement.Amount);
        Assert.HasCount(2, policy.Versions);
        Assert.AreEqual(150.00m, policy.PremiumInForce);
    }

    [TestMethod]
    public void AC03_9_AndAC04_4_CancelledOrExpiredPolicies_CannotChange()
    {
        var cancelled = ThousandEuroPolicy();
        cancelled.Cancel(Date(2027, 9, 1), "closed", "maria", Utc(2027, 6, 1));

        AssertCode(ErrorCodes.PolicyNotActive, () =>
            cancelled.Endorse(300_000m, Date(2027, 7, 2), "x", "maria", Utc(2027, 6, 1), RuleV1)); // AC-04.5: before effective date
        AssertCode(ErrorCodes.PolicyNotActive, () =>
            cancelled.Cancel(Date(2027, 9, 1), "x", "maria", Utc(2027, 6, 1)));

        var expired = ThousandEuroPolicy();
        AssertCode(ErrorCodes.PolicyNotActive, () =>
            expired.Cancel(Date(2027, 12, 31), "x", "maria", Utc(2028, 1, 1)));
    }

    [TestMethod]
    [DataRow(BusinessType.Restaurant, 400_000, 900_000, false, "AC-03.11 increase into review territory")]
    [DataRow(BusinessType.Restaurant, 600_000, 650_000, false, "AC-03.11 approved quote, further increase")]
    [DataRow(BusinessType.Restaurant, 900_000, 450_000, true, "AC-03.11 decrease always allowed")]
    [DataRow(BusinessType.Office, 400_000, 900_000, true, "AC-03.11 below thresholds")]
    public void AC03_11_Endorsement_CannotBypassReview(BusinessType type, int from, int to, bool allowed, string caseId)
    {
        var policy = NewPolicy(type, from, Date(2027, 1, 1));

        void Endorse() => policy.Endorse(to, Date(2027, 7, 2), "change", "maria", Utc(2027, 6, 1), RuleV1);

        if (allowed)
        {
            Endorse();
            Assert.AreEqual((decimal)to, policy.CurrentInsuredValue, caseId);
        }
        else
        {
            AssertCode(ErrorCodes.EndorsementRequiresReview, Endorse);
        }
    }

    [TestMethod]
    public void AC03_11_Rejection_ExplainsWhichReviewReasonsApply()
    {
        var policy = NewPolicy(BusinessType.Restaurant, 400_000, Date(2027, 1, 1));

        var ex = Assert.ThrowsExactly<DomainException>(() =>
            policy.Endorse(1_200_000m, Date(2027, 7, 2), "change", "maria", Utc(2027, 6, 1), RuleV1));

        // The detail carries the reasons only; the action for the agent is the UI's message (NFR2).
        Assert.AreEqual(
            "The new insured value requires review: Insured value above 1,000,000.00; Restaurant with insured value above 500,000.00.",
            ex.Message);
    }

    [TestMethod]
    public void AC03_10_ReasonIsRequired()
    {
        var policy = ThousandEuroPolicy();

        var ex = Assert.ThrowsExactly<DomainException>(() =>
            policy.Endorse(300_000m, Date(2027, 7, 2), "   ", "maria", Utc(2027, 6, 1), RuleV1));
        Assert.AreEqual("reason", ex.Field);
        Assert.HasCount(1, policy.Movements, "nothing is recorded when the request is invalid");
    }

    private static void AssertCode(string expectedCode, Action action) =>
        Assert.AreEqual(expectedCode, Assert.ThrowsExactly<DomainException>(action).Code);
}
