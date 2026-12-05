using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Northgate.Policies.Application.DTO;

namespace Northgate.Policies.Application.IntegrationTest;

/// <summary>End-to-end HTTP tests of the API contract (api-contract.md) and the error format (NFR2).</summary>
[TestClass]
public sealed class ApiTests
{
    private NorthgateApiFactory _factory = null!;
    private HttpClient _client = null!;

    [TestInitialize]
    public void Start()
    {
        _factory = new NorthgateApiFactory();
        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void Stop()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    // ---------- helpers ----------

    private static object Restaurant600K => new
    {
        businessName = "La Bella Restaurant", businessType = "Restaurant", insuredValue = 600000.00m,
        startDate = "2026-12-15", jurisdiction = "ES"
    };

    private static object OfficeQuote(string name = "Bellavista Office", decimal value = 200000m) => new
    {
        businessName = name, businessType = "Office", insuredValue = value, startDate = "2026-12-15", jurisdiction = "ES"
    };

    private Task<HttpResponseMessage> Send(HttpMethod method, string url, object? body = null, string? agent = "maria")
    {
        var request = new HttpRequestMessage(method, url);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (agent is not null) request.Headers.Add("X-Agent-Name", agent);
        return _client.SendAsync(request);
    }

    private Task<HttpResponseMessage> Post(string url, object? body = null, string? agent = "maria") => Send(HttpMethod.Post, url, body, agent);

    private async Task<T> Read<T>(HttpResponseMessage response, HttpStatusCode expected)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.AreEqual(expected, response.StatusCode, text);
        return JsonSerializer.Deserialize<T>(text, JsonSerializerOptions.Web)!;
    }

    /// <summary>Asserts the NFR2 format and returns the problem document.</summary>
    private static async Task<JsonElement> AssertProblem(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.AreEqual(status, response.StatusCode, text);
        Assert.AreEqual("application/problem+json", response.Content.Headers.ContentType?.MediaType, text);

        var problem = JsonDocument.Parse(text).RootElement;
        Assert.AreEqual(code, problem.GetProperty("code").GetString(), text);
        Assert.AreEqual((int)status, problem.GetProperty("status").GetInt32());
        Assert.IsFalse(string.IsNullOrEmpty(problem.GetProperty("title").GetString()));
        Assert.IsFalse(string.IsNullOrEmpty(problem.GetProperty("traceId").GetString()));
        Assert.AreEqual("https://northgate.example/errors/" + code.ToLowerInvariant().Replace('_', '-'),
            problem.GetProperty("type").GetString());
        return problem;
    }

    private static string[] ErrorFields(JsonElement problem) =>
        problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToArray();

    private async Task<string> IssuedOfficePolicy(string name = "Bellavista Office", decimal value = 200000m)
    {
        var quote = await Read<QuoteDto>(await Post("/api/quotes", OfficeQuote(name, value)), HttpStatusCode.Created);
        var policy = await Read<PolicyDetailDto>(await Post($"/api/quotes/{quote.QuoteNumber}/issue"), HttpStatusCode.Created);
        return policy.PolicyNumber;
    }

    // ---------- E1 catalogs ----------

    [TestMethod]
    public async Task E1_Catalogs_ExposeRatesJurisdictionsAndLimits()
    {
        var catalogs = await Read<CatalogsDto>(await _client.GetAsync("/api/catalogs"), HttpStatusCode.OK);

        Assert.HasCount(4, catalogs.BusinessTypes);
        Assert.AreEqual(3.40m, catalogs.BusinessTypes.Single(b => b.Code == "Restaurant").RatePerThousand);
        Assert.HasCount(9, catalogs.Jurisdictions);
        Assert.AreEqual(new DateOnly(2026, 12, 5), catalogs.Jurisdictions.Single(j => j.Code == "ES").Today);
        Assert.AreEqual(150.00m, catalogs.Limits.MinimumAnnualPremium);
        Assert.AreEqual(60, catalogs.Limits.MaxStartDateDaysAhead);
    }

    // ---------- R01 quote ----------

    [TestMethod]
    public async Task AC01_1_CreateQuote_Returns201_WithPremiumReviewAndLocation()
    {
        var response = await Post("/api/quotes", Restaurant600K);
        var quote = await Read<QuoteDto>(response, HttpStatusCode.Created);

        Assert.AreEqual("/api/quotes/Q-000001", response.Headers.Location?.AbsolutePath);
        Assert.AreEqual("Q-000001", quote.QuoteNumber);
        Assert.AreEqual(2244.00m, quote.AnnualPremium);
        Assert.IsTrue(quote.Rating.LargeValueLoadingApplied);
        Assert.AreEqual(new DateOnly(2027, 12, 14), quote.EndDate);
        Assert.AreEqual(new DateOnly(2027, 1, 4), quote.ValidUntil);
        Assert.AreEqual("PendingReview", quote.Status);
        CollectionAssert.AreEqual(new[] { "Restaurant with insured value above 500,000.00" }, quote.ReviewReasons.ToArray());
        Assert.AreEqual("maria", quote.CreatedBy);
    }

    [TestMethod]
    public async Task AC01_9_MissingAgentName_Is400AgentNameRequired()
    {
        await AssertProblem(await Post("/api/quotes", Restaurant600K, agent: null), HttpStatusCode.BadRequest, "AGENT_NAME_REQUIRED");
        await AssertProblem(await Post("/api/quotes", Restaurant600K, agent: "   "), HttpStatusCode.BadRequest, "AGENT_NAME_REQUIRED");
    }

    [TestMethod]
    public async Task ACN2_2_InvalidFields_ReturnEveryFieldErrorAtOnce()
    {
        var problem = await AssertProblem(
            await Post("/api/quotes", new { businessName = "", businessType = "Office", insuredValue = 5000m, jurisdiction = "ES" }),
            HttpStatusCode.BadRequest, "VALIDATION_FAILED");

        CollectionAssert.AreEqual(new[] { "businessName", "insuredValue", "startDate" }, ErrorFields(problem));
    }

    [TestMethod]
    public async Task ACN2_2_MalformedJsonValue_IsAlsoValidationFailed()
    {
        var problem = await AssertProblem(
            await Post("/api/quotes", new { businessName = "Shop", businessType = "Office", insuredValue = 50000m, startDate = "not-a-date", jurisdiction = "ES" }),
            HttpStatusCode.BadRequest, "VALIDATION_FAILED");

        CollectionAssert.AreEqual(new[] { "startDate" }, ErrorFields(problem));
        Assert.AreEqual("The value is not valid.", problem.GetProperty("errors").GetProperty("startDate")[0].GetString());
    }

    [TestMethod]
    public async Task AC01_4_6_8_DomainValidation_UsesTheSameFormat()
    {
        var startDate = await AssertProblem(
            await Post("/api/quotes", new { businessName = "Shop", businessType = "Office", insuredValue = 50000m, startDate = "2027-02-04", jurisdiction = "ES" }),
            HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        CollectionAssert.AreEqual(new[] { "startDate" }, ErrorFields(startDate));

        var type = await AssertProblem(
            await Post("/api/quotes", new { businessName = "Shop", businessType = "Bakery", insuredValue = 50000m, startDate = "2026-12-15", jurisdiction = "ES" }),
            HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        CollectionAssert.AreEqual(new[] { "businessType" }, ErrorFields(type));

        var jurisdiction = await AssertProblem(
            await Post("/api/quotes", new { businessName = "Shop", businessType = "Office", insuredValue = 50000m, startDate = "2026-12-15", jurisdiction = "XX" }),
            HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        CollectionAssert.AreEqual(new[] { "jurisdiction" }, ErrorFields(jurisdiction));
    }

    // ---------- R07 review + R02 issue ----------

    [TestMethod]
    public async Task R07_R02_ReviewThenIssue_WithFourEyes()
    {
        await Post("/api/quotes", Restaurant600K, agent: "maria");

        await AssertProblem(await Post("/api/quotes/Q-000001/issue"), HttpStatusCode.UnprocessableEntity, "QUOTE_REVIEW_PENDING");
        await AssertProblem(await Post("/api/quotes/Q-000001/approve", new { comment = "ok" }, agent: "MARIA"),
            HttpStatusCode.UnprocessableEntity, "REVIEWER_MUST_DIFFER_FROM_CREATOR");

        var approved = await Read<QuoteDto>(
            await Post("/api/quotes/Q-000001/approve", new { comment = "Premises inspected." }, agent: "juan"), HttpStatusCode.OK);
        Assert.AreEqual("ReadyToIssue", approved.Status);
        Assert.AreEqual("Approved", approved.Review?.Decision);
        Assert.AreEqual("juan", approved.Review?.DecidedBy);

        await AssertProblem(await Post("/api/quotes/Q-000001/reject", new { comment = "late" }, agent: "ana"),
            HttpStatusCode.Conflict, "QUOTE_ALREADY_REVIEWED");

        var issue = await Post("/api/quotes/Q-000001/issue");
        var policy = await Read<PolicyDetailDto>(issue, HttpStatusCode.Created);
        Assert.AreEqual("/api/policies/NGC-2026-000001", issue.Headers.Location?.AbsolutePath);
        Assert.AreEqual(2244.00m, policy.PremiumInForce);
        Assert.AreEqual("Active", policy.Status);
        Assert.AreEqual("Issued from quote Q-000001", policy.Movements.Single().Reason);

        await AssertProblem(await Post("/api/quotes/Q-000001/issue"), HttpStatusCode.Conflict, "QUOTE_ALREADY_ISSUED");
    }

    [TestMethod]
    public async Task AC02_3_ExpiredQuote_CannotBeIssued()
    {
        await Post("/api/quotes", new { businessName = "Shop", businessType = "Office", insuredValue = 50000m, startDate = "2027-01-30", jurisdiction = "ES" });
        _factory.Clock.UtcNow = new DateTime(2027, 1, 5, 10, 0, 0, DateTimeKind.Utc);

        await AssertProblem(await Post("/api/quotes/Q-000001/issue"), HttpStatusCode.UnprocessableEntity, "QUOTE_EXPIRED");
    }

    // ---------- R03 / R04 / R05 ----------

    [TestMethod]
    public async Task R03_R04_R05_EndorseCancelAndHistory()
    {
        var number = await IssuedOfficePolicy(value: 600_000m); // Office 600,000 → 792.00

        _factory.Clock.UtcNow = new DateTime(2027, 5, 20, 8, 0, 0, DateTimeKind.Utc);
        var endorsed = await Read<PolicyDetailDto>(await Post($"/api/policies/{number}/endorsements",
            new { newInsuredValue = 700000m, effectiveDate = "2027-06-01", reason = "Second floor" }), HttpStatusCode.Created);
        Assert.AreEqual(924.00m, endorsed.PremiumInForce);
        Assert.AreEqual(71.24m, endorsed.Movements.Last().Amount, "(924 − 792) × 197 ÷ 365");

        await AssertProblem(await Post($"/api/policies/{number}/endorsements",
            new { newInsuredValue = 650000m, effectiveDate = "2027-05-19", reason = "x" }), HttpStatusCode.UnprocessableEntity, "EFFECTIVE_DATE_IN_PAST");

        _factory.Clock.UtcNow = new DateTime(2027, 9, 1, 8, 0, 0, DateTimeKind.Utc);
        await Read<PolicyDetailDto>(await Post($"/api/policies/{number}/cancellation",
            new { effectiveDate = "2027-09-15", reason = "Business closed" }, agent: "ana"), HttpStatusCode.Created);

        var history = await Read<PolicyDetailDto>(await _client.GetAsync($"/api/policies/{number}"), HttpStatusCode.OK);
        Assert.AreEqual("Cancelled", history.Status);
        Assert.AreEqual(new DateOnly(2027, 9, 15), history.CancellationEffectiveDate);
        Assert.HasCount(2, history.Versions);
        CollectionAssert.AreEqual(new[] { "Issue", "Endorsement", "Cancellation" }, history.Movements.Select(m => m.Type).ToArray());
        Assert.AreEqual(-230.37m, history.Movements[2].Amount, "924 × 91 ÷ 365 = 230.367");
        Assert.AreEqual("ana", history.Movements[2].RecordedBy);
        Assert.AreEqual("Business closed", history.Movements[2].Reason);
        Assert.AreEqual(632.87m, history.NetPremium, "792.00 + 71.24 − 230.37");

        await AssertProblem(await Post($"/api/policies/{number}/endorsements",
            new { newInsuredValue = 650000m, effectiveDate = "2027-09-20", reason = "x" }), HttpStatusCode.Conflict, "POLICY_NOT_ACTIVE");
    }

    [TestMethod]
    public async Task AC03_11_EndorsementIntoReviewTerritory_IsRejected()
    {
        var number = await IssuedOfficePolicy(value: 900_000m);

        var problem = await AssertProblem(await Post($"/api/policies/{number}/endorsements",
            new { newInsuredValue = 1_200_000m, effectiveDate = "2026-12-20", reason = "Bigger premises" }),
            HttpStatusCode.UnprocessableEntity, "ENDORSEMENT_REQUIRES_REVIEW");

        StringAssert.Contains(problem.GetProperty("detail").GetString(), "Insured value above 1,000,000.00");
    }

    [TestMethod]
    public async Task NotFound_UsesTheErrorCatalog()
    {
        await AssertProblem(await _client.GetAsync("/api/quotes/Q-999999"), HttpStatusCode.NotFound, "QUOTE_NOT_FOUND");
        await AssertProblem(await _client.GetAsync("/api/policies/NGC-2026-999999"), HttpStatusCode.NotFound, "POLICY_NOT_FOUND");
        await AssertProblem(await Post("/api/policies/NGC-2026-999999/cancellation", new { effectiveDate = "2026-12-20", reason = "x" }),
            HttpStatusCode.NotFound, "POLICY_NOT_FOUND");
    }

    [TestMethod]
    public async Task ACN2_1_UnknownRoute_IsAlsoAProblem()
    {
        await AssertProblem(await _client.GetAsync("/api/does-not-exist"), HttpStatusCode.NotFound, "NOT_FOUND");
    }

    // ---------- R06 search ----------

    [TestMethod]
    public async Task R06_SearchPolicies_PaginatedAndFiltered()
    {
        await IssuedOfficePolicy("La Bella Restaurant");
        await IssuedOfficePolicy("Bellavista Shop");
        await IssuedOfficePolicy("Taller Norte");

        var page = await Read<PagedResultDto<PolicySummaryDto>>(
            await _client.GetAsync("/api/policies?search=bella&page=1&pageSize=1"), HttpStatusCode.OK);
        Assert.AreEqual(2, page.TotalCount);
        Assert.AreEqual(2, page.TotalPages);
        Assert.AreEqual("Bellavista Shop", page.Items.Single().BusinessName);
        Assert.AreEqual(240.00m, page.Items.Single().PremiumInForce, "Office 200,000 → 240.00");

        var active = await Read<PagedResultDto<PolicySummaryDto>>(await _client.GetAsync("/api/policies?status=active"), HttpStatusCode.OK);
        Assert.AreEqual(3, active.TotalCount);

        var none = await Read<PagedResultDto<PolicySummaryDto>>(await _client.GetAsync("/api/policies?search=zzz"), HttpStatusCode.OK);
        Assert.AreEqual(0, none.TotalCount);
        Assert.HasCount(0, none.Items);

        CollectionAssert.AreEqual(new[] { "pageSize" },
            ErrorFields(await AssertProblem(await _client.GetAsync("/api/policies?pageSize=51"), HttpStatusCode.BadRequest, "VALIDATION_FAILED")));
        CollectionAssert.AreEqual(new[] { "status" },
            ErrorFields(await AssertProblem(await _client.GetAsync("/api/policies?status=Pending"), HttpStatusCode.BadRequest, "VALIDATION_FAILED")));
    }

    [TestMethod]
    public async Task AC06_6_QuoteList_FiltersByStatus()
    {
        await Post("/api/quotes", Restaurant600K);
        await Post("/api/quotes", OfficeQuote());

        var pending = await Read<PagedResultDto<QuoteSummaryDto>>(
            await _client.GetAsync("/api/quotes?status=PendingReview"), HttpStatusCode.OK);

        Assert.AreEqual("Q-000001", pending.Items.Single().QuoteNumber);
        Assert.AreEqual("PendingReview", pending.Items.Single().Status);
    }

    // ---------- R07 rule ----------

    [TestMethod]
    public async Task R07_ReviewRule_IsVisibleAndChangeableWithHistory()
    {
        var current = await Read<ReviewRuleDto>(await _client.GetAsync("/api/review-rule"), HttpStatusCode.OK);
        Assert.AreEqual(1, current.Version);
        StringAssert.StartsWith(current.Description, "Review is required when the insured value is above 1,000,000.00");

        var v2 = await Read<ReviewRuleDto>(await Send(HttpMethod.Put, "/api/review-rule", new
        {
            maxInsuredValueWithoutReview = 800000m, highRiskBusinessTypes = new[] { "restaurant" },
            highRiskMaxInsuredValueWithoutReview = 400000m, reason = "Tighter limits"
        }, agent: "ana"), HttpStatusCode.Created);
        Assert.AreEqual(2, v2.Version);
        CollectionAssert.AreEqual(new[] { "Restaurant" }, v2.HighRiskBusinessTypes.ToArray());
        Assert.AreEqual("ana", v2.CreatedBy);

        var versions = await Read<List<ReviewRuleDto>>(await _client.GetAsync("/api/review-rule/versions"), HttpStatusCode.OK);
        CollectionAssert.AreEqual(new[] { 2, 1 }, versions.Select(v => v.Version).ToArray());

        var invalid = await AssertProblem(await Send(HttpMethod.Put, "/api/review-rule", new
        {
            maxInsuredValueWithoutReview = 5m, highRiskBusinessTypes = Array.Empty<string>(),
            highRiskMaxInsuredValueWithoutReview = 400000m, reason = ""
        }), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        CollectionAssert.AreEqual(new[] { "maxInsuredValueWithoutReview", "reason" }, ErrorFields(invalid));
    }

    // ---------- Swagger ----------

    [TestMethod]
    public async Task Swagger_DocumentsEveryEndpointAndTheAgentHeader()
    {
        var json = await _client.GetStringAsync("/swagger/v1/swagger.json");
        var doc = JsonDocument.Parse(json).RootElement;
        var paths = doc.GetProperty("paths").EnumerateObject().Select(p => p.Name).ToList();

        foreach (var path in new[]
                 {
                     "/api/catalogs", "/api/quotes", "/api/quotes/{quoteNumber}", "/api/quotes/{quoteNumber}/approve",
                     "/api/quotes/{quoteNumber}/reject", "/api/quotes/{quoteNumber}/issue", "/api/policies",
                     "/api/policies/{policyNumber}", "/api/policies/{policyNumber}/endorsements",
                     "/api/policies/{policyNumber}/cancellation", "/api/review-rule", "/api/review-rule/versions"
                 })
        {
            CollectionAssert.Contains(paths, path);
        }

        var createQuote = doc.GetProperty("paths").GetProperty("/api/quotes").GetProperty("post");
        var header = createQuote.GetProperty("parameters").EnumerateArray().Single(p => p.GetProperty("name").GetString() == "X-Agent-Name");
        Assert.IsTrue(header.GetProperty("required").GetBoolean());
        StringAssert.Contains(createQuote.GetProperty("summary").GetString(), "R01");
    }
}
