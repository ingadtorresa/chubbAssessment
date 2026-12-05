using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Interface;
using Northgate.Policies.Infrastructure.Data;

namespace Northgate.Policies.Application.IntegrationTest;

/// <summary>Domain services against the real SQLite schema (migration, seed, triggers, sequences, filters).</summary>
[TestClass]
public sealed class PersistenceTests
{
    private static readonly DateTime Today = new(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc);

    private static CreateQuoteCommand Restaurant600K(string name = "La Bella Restaurant") =>
        new(name, BusinessType.Restaurant, 600_000m, new DateOnly(2026, 12, 15), "ES");

    private static CreateQuoteCommand Office(string name, decimal value = 200_000m) =>
        new(name, BusinessType.Office, value, new DateOnly(2026, 12, 15), "ES");

    [TestMethod]
    public async Task Migration_SeedsReviewRuleVersion1()
    {
        await using var host = await DomainTestHost.StartAsync(Today);

        var rule = await host.InScopeAsync(sp => sp.GetRequiredService<IReviewRuleDomain>().GetCurrentAsync());

        Assert.AreEqual(1, rule.Version);
        Assert.AreEqual(1_000_000m, rule.MaxInsuredValueWithoutReview);
        CollectionAssert.AreEqual(new[] { BusinessType.Restaurant, BusinessType.Workshop }, rule.HighRiskBusinessTypes);
    }

    [TestMethod]
    public async Task FullFlow_QuoteReviewIssueEndorseCancel_IsPersistedWithWhoWhenWhy()
    {
        await using var host = await DomainTestHost.StartAsync(Today);

        var quote = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Restaurant600K(), "maria"));
        Assert.AreEqual("Q-000001", quote.QuoteNumber);
        Assert.AreEqual(2244.00m, quote.AnnualPremium);
        Assert.AreEqual(QuoteStatus.PendingReview, quote.GetStatus(host.Clock.UtcNow));

        await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().ApproveAsync("q-000001", "Premises inspected.", "juan"));
        var policy = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().IssueAsync("Q-000001", "maria"));
        Assert.AreEqual("NGC-2026-000001", policy.PolicyNumber);

        host.Clock.UtcNow = new DateTime(2027, 5, 20, 8, 0, 0, DateTimeKind.Utc);
        await host.InScopeAsync(sp => sp.GetRequiredService<IPoliciesDomain>()
            .EndorseAsync("NGC-2026-000001", 450_000m, new DateOnly(2027, 6, 1), "Sold a dining room", "maria"));

        host.Clock.UtcNow = new DateTime(2027, 9, 1, 8, 0, 0, DateTimeKind.Utc);
        await host.InScopeAsync(sp => sp.GetRequiredService<IPoliciesDomain>()
            .CancelAsync("NGC-2026-000001", new DateOnly(2027, 9, 15), "Business closed", "ana"));

        var reloaded = await host.InScopeAsync(sp => sp.GetRequiredService<IPoliciesDomain>().GetAsync("NGC-2026-000001"));
        var reloadedQuote = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().GetAsync("Q-000001"));

        Assert.AreEqual(PolicyStatus.Cancelled, reloaded.GetStatus(host.Clock.UtcNow));
        Assert.AreEqual(new DateOnly(2026, 12, 15), reloaded.StartDate);
        Assert.AreEqual(DateTimeKind.Utc, reloaded.IssuedAtUtc.Kind);
        Assert.HasCount(2, reloaded.Versions);
        Assert.HasCount(3, reloaded.Movements);
        Assert.AreEqual(1530.00m, reloaded.PremiumInForce, "Restaurant 450,000 → 1,530.00");

        var endorsement = reloaded.Movements.Single(m => m.Type == MovementType.Endorsement);
        Assert.AreEqual(-385.36m, endorsement.Amount, "(1530 − 2244) × 197 ÷ 365");
        Assert.AreEqual("maria", endorsement.RecordedBy);
        Assert.AreEqual("Sold a dining room", endorsement.Reason);

        var cancellation = reloaded.Movements.Single(m => m.Type == MovementType.Cancellation);
        Assert.AreEqual(-381.45m, cancellation.Amount, "1530 × 91 ÷ 365");
        Assert.AreEqual("ana", cancellation.RecordedBy);

        Assert.AreEqual("NGC-2026-000001", reloadedQuote.PolicyNumber);
        Assert.AreEqual("juan", reloadedQuote.ReviewedBy);
        CollectionAssert.AreEqual(new[] { "Restaurant with insured value above 500,000.00" }, reloadedQuote.ReviewReasons);
    }

    [TestMethod]
    public async Task ACN1_3_HistoryTables_RejectUpdateAndDelete()
    {
        await using var host = await DomainTestHost.StartAsync(Today);
        await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Office("Shop"), "maria"));
        await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().IssueAsync("Q-000001", "maria"));

        string[] statements =
        {
            "UPDATE PremiumMovements SET Amount = 0",
            "DELETE FROM PremiumMovements",
            "UPDATE PolicyVersions SET InsuredValue = 1",
            "DELETE FROM PolicyVersions",
            "UPDATE ReviewRuleVersions SET Reason = 'tampered'",
            "DELETE FROM ReviewRuleVersions",
        };

        foreach (var sql in statements)
        {
            var ex = await Assert.ThrowsAsync<SqliteException>(() =>
                host.InScopeAsync(sp => sp.GetRequiredService<NorthgateDbContext>().Database.ExecuteSqlRawAsync(sql)));
            StringAssert.Contains(ex.Message, "append-only", sql);
        }
    }

    [TestMethod]
    public async Task InvalidQuote_DoesNotConsumeANumber()
    {
        await using var host = await DomainTestHost.StartAsync(Today);
        var quotes = (IServiceProvider sp) => sp.GetRequiredService<IQuotesDomain>();

        await Assert.ThrowsAsync<DomainException>(() =>
            host.InScopeAsync(sp => quotes(sp).CreateAsync(Office("Shop") with { Jurisdiction = "XX" }, "maria")));
        await Assert.ThrowsAsync<DomainException>(() =>
            host.InScopeAsync(sp => quotes(sp).CreateAsync(Office("Shop", 5_000m), "maria")));

        var quote = await host.InScopeAsync(sp => quotes(sp).CreateAsync(Office("Shop"), "maria"));
        Assert.AreEqual("Q-000001", quote.QuoteNumber);
    }

    [TestMethod]
    public async Task R06_SearchPolicies_ByTextStatusAndPage()
    {
        await using var host = await DomainTestHost.StartAsync(Today);
        foreach (var name in new[] { "La Bella Restaurant", "Bellavista Shop", "Taller Norte" })
        {
            var q = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Office(name), "maria"));
            await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().IssueAsync(q.QuoteNumber, "maria"));
        }

        await host.InScopeAsync(sp => sp.GetRequiredService<IPoliciesDomain>()
            .CancelAsync("NGC-2026-000003", new DateOnly(2026, 12, 20), "closed", "maria"));

        var policies = (IServiceProvider sp) => sp.GetRequiredService<IPoliciesDomain>();

        var bella = await host.InScopeAsync(sp => policies(sp).SearchAsync("BELLA", null, 1, 10));
        Assert.AreEqual(2, bella.TotalCount);
        Assert.AreEqual("NGC-2026-000002", bella.Items[0].PolicyNumber, "newest first");

        var byNumber = await host.InScopeAsync(sp => policies(sp).SearchAsync("ngc-2026-00000", null, 1, 2));
        Assert.AreEqual(3, byNumber.TotalCount);
        Assert.HasCount(2, byNumber.Items);
        Assert.AreEqual(2, byNumber.TotalPages);

        var cancelled = await host.InScopeAsync(sp => policies(sp).SearchAsync(null, PolicyStatus.Cancelled, 1, 10));
        Assert.AreEqual("NGC-2026-000003", cancelled.Items.Single().PolicyNumber);

        Assert.AreEqual(2, (await host.InScopeAsync(sp => policies(sp).SearchAsync(null, PolicyStatus.Active, 1, 10))).TotalCount);

        host.Clock.UtcNow = new DateTime(2027, 12, 14, 23, 0, 0, DateTimeKind.Utc); // 00:00 Madrid after the end date
        Assert.AreEqual(2, (await host.InScopeAsync(sp => policies(sp).SearchAsync(null, PolicyStatus.Expired, 1, 10))).TotalCount);
        Assert.AreEqual(0, (await host.InScopeAsync(sp => policies(sp).SearchAsync(null, PolicyStatus.Active, 1, 10))).TotalCount);

        var none = await host.InScopeAsync(sp => policies(sp).SearchAsync("zzz", null, 1, 10));
        Assert.AreEqual(0, none.TotalCount);

        var ex = await Assert.ThrowsAsync<DomainException>(() => host.InScopeAsync(sp => policies(sp).SearchAsync(null, null, 1, 51)));
        Assert.AreEqual("pageSize", ex.Field);
    }

    [TestMethod]
    public async Task R07_QuoteList_FiltersPendingReview()
    {
        await using var host = await DomainTestHost.StartAsync(Today);
        await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Restaurant600K(), "maria"));
        await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Office("Shop"), "maria"));

        var pending = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().SearchAsync(null, QuoteStatus.PendingReview, 1, 10));
        var ready = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().SearchAsync(null, QuoteStatus.ReadyToIssue, 1, 10));

        Assert.AreEqual("Q-000001", pending.Items.Single().QuoteNumber);
        Assert.AreEqual("Q-000002", ready.Items.Single().QuoteNumber);

        host.Clock.UtcNow = new DateTime(2027, 1, 4, 23, 0, 0, DateTimeKind.Utc); // 00:00 Madrid on 2027-01-05
        var expired = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().SearchAsync(null, QuoteStatus.Expired, 1, 10));
        Assert.AreEqual(2, expired.TotalCount);
    }

    [TestMethod]
    public async Task R07_RuleChange_CreatesNewVersion_UsedByNewQuotesOnly()
    {
        await using var host = await DomainTestHost.StartAsync(Today);
        var before = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Office("Shop", 400_000m), "maria"));

        var v2 = await host.InScopeAsync(sp => sp.GetRequiredService<IReviewRuleDomain>()
            .ChangeAsync(300_000m, new[] { BusinessType.Restaurant }, 200_000m, "Tighter limits", "ana"));
        var after = await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Office("Shop 2", 400_000m), "maria"));
        var versions = await host.InScopeAsync(sp => sp.GetRequiredService<IReviewRuleDomain>().GetVersionsAsync());

        Assert.AreEqual(2, v2.Version);
        Assert.IsFalse(before.RequiresReview);
        Assert.IsTrue(after.RequiresReview);
        Assert.AreEqual(2, after.ReviewRuleVersion);
        CollectionAssert.AreEqual(new[] { 2, 1 }, versions.Select(v => v.Version).ToArray());
        Assert.AreEqual("ana", versions[0].CreatedBy);
    }

    [TestMethod]
    public async Task NFR5_ConcurrentChangesToTheSamePolicy_SecondOneFails()
    {
        await using var host = await DomainTestHost.StartAsync(Today);
        await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().CreateAsync(Office("Shop"), "maria"));
        await host.InScopeAsync(sp => sp.GetRequiredService<IQuotesDomain>().IssueAsync("Q-000001", "maria"));

        await using var scopeA = host.Provider.CreateAsyncScope();
        await using var scopeB = host.Provider.CreateAsyncScope();
        var domainA = scopeA.ServiceProvider.GetRequiredService<IPoliciesDomain>();
        var domainB = scopeB.ServiceProvider.GetRequiredService<IPoliciesDomain>();
        var policyA = await domainA.GetAsync("NGC-2026-000001");
        var policyB = await domainB.GetAsync("NGC-2026-000001");

        policyA.Endorse(300_000m, new DateOnly(2027, 1, 1), "A", "maria", host.Clock.UtcNow, ReviewRuleVersion.Initial(Today));
        await scopeA.ServiceProvider.GetRequiredService<Northgate.Policies.Infrastructure.Interface.IUnitOfWork>().SaveChangesAsync();

        policyB.Cancel(new DateOnly(2027, 1, 1), "B", "juan", host.Clock.UtcNow);
        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            scopeB.ServiceProvider.GetRequiredService<Northgate.Policies.Infrastructure.Interface.IUnitOfWork>().SaveChangesAsync());
        Assert.AreEqual(ErrorCodes.ConcurrencyConflict, ex.Code);
    }
}
