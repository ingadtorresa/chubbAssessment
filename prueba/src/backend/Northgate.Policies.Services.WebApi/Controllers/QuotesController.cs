using Microsoft.AspNetCore.Mvc;
using Northgate.Policies.Application.DTO;
using Northgate.Policies.Application.Interface;
using Northgate.Policies.Services.WebApi.Modules.Agent;

namespace Northgate.Policies.Services.WebApi.Controllers
{
    /// <summary>Quotes (R01), their review (R07) and the issue of policies from them (R02).</summary>
    [ApiController]
    [Route("api/quotes")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError, "application/problem+json")]
    public class QuotesController : ControllerBase
    {
        private readonly IQuotesApplication _quotes;

        public QuotesController(IQuotesApplication quotes)
        {
            _quotes = quotes;
        }

        /// <summary>R01 — Creates a quote and returns its annual premium and review result.</summary>
        /// <remarks>
        /// The premium follows the rating rules (ceiling to the cent, 10% loading above 500,000, minimum 150.00).
        /// The start date must be between today and today + 60 days in the jurisdiction's time zone.
        /// The quote is valid until creation date + 30 days.
        /// </remarks>
        /// <param name="request">Business, insured value, start date and jurisdiction.</param>
        /// <param name="agentName">Agent creating the quote.</param>
        /// <response code="201">Quote created. <c>Location</c> points to it.</response>
        /// <response code="400">VALIDATION_FAILED (see <c>errors</c>) or AGENT_NAME_REQUIRED.</response>
        [HttpPost]
        [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        public async Task<ActionResult<QuoteDto>> Create(
            [FromBody] CreateQuoteRequest request,
            [FromHeader(Name = AgentName.Header)] string? agentName)
        {
            var quote = await _quotes.CreateAsync(request, AgentName.Require(agentName));
            return CreatedAtAction(nameof(Get), new { quoteNumber = quote.QuoteNumber }, quote);
        }

        /// <summary>R06 / R07 — Lists quotes, newest first, paginated.</summary>
        /// <param name="search">Partial, case-insensitive match on quote number or business name.</param>
        /// <param name="status">PendingReview, ReadyToIssue, Issued, Rejected or Expired.</param>
        /// <param name="page">Page number, from 1.</param>
        /// <param name="pageSize">1 to 50.</param>
        /// <response code="200">A page of quotes (empty when nothing matches).</response>
        /// <response code="400">VALIDATION_FAILED: invalid status, page or pageSize.</response>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<QuoteSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        public async Task<ActionResult<PagedResultDto<QuoteSummaryDto>>> Search(
            [FromQuery] string? search, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
            await _quotes.SearchAsync(search, status, page, pageSize);

        /// <summary>Gets a quote with its status and review.</summary>
        /// <param name="quoteNumber">e.g. Q-000001</param>
        /// <response code="200">The quote.</response>
        /// <response code="404">QUOTE_NOT_FOUND.</response>
        [HttpGet("{quoteNumber}")]
        [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<QuoteDto>> Get(string quoteNumber) => await _quotes.GetAsync(quoteNumber);

        /// <summary>R07 — Approves a quote that requires review.</summary>
        /// <remarks>Four-eyes: the reviewer must be a different agent from the creator.</remarks>
        /// <param name="quoteNumber">e.g. Q-000001</param>
        /// <param name="request">Comment explaining the decision.</param>
        /// <param name="agentName">Reviewer.</param>
        /// <response code="200">Quote approved; it can now be issued.</response>
        /// <response code="400">VALIDATION_FAILED or AGENT_NAME_REQUIRED.</response>
        /// <response code="404">QUOTE_NOT_FOUND.</response>
        /// <response code="409">QUOTE_ALREADY_REVIEWED, QUOTE_ALREADY_ISSUED or CONCURRENCY_CONFLICT.</response>
        /// <response code="422">QUOTE_REVIEW_NOT_REQUIRED, QUOTE_EXPIRED or REVIEWER_MUST_DIFFER_FROM_CREATOR.</response>
        [HttpPost("{quoteNumber}/approve")]
        [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
        public async Task<ActionResult<QuoteDto>> Approve(string quoteNumber, [FromBody] ReviewQuoteRequest request,
            [FromHeader(Name = AgentName.Header)] string? agentName) =>
            await _quotes.ApproveAsync(quoteNumber, request, AgentName.Require(agentName));

        /// <summary>R07 — Rejects a quote that requires review. A rejected quote cannot be issued.</summary>
        /// <param name="quoteNumber">e.g. Q-000001</param>
        /// <param name="request">Comment explaining the decision.</param>
        /// <param name="agentName">Reviewer.</param>
        /// <response code="200">Quote rejected.</response>
        /// <response code="400">VALIDATION_FAILED or AGENT_NAME_REQUIRED.</response>
        /// <response code="404">QUOTE_NOT_FOUND.</response>
        /// <response code="409">QUOTE_ALREADY_REVIEWED, QUOTE_ALREADY_ISSUED or CONCURRENCY_CONFLICT.</response>
        /// <response code="422">QUOTE_REVIEW_NOT_REQUIRED, QUOTE_EXPIRED or REVIEWER_MUST_DIFFER_FROM_CREATOR.</response>
        [HttpPost("{quoteNumber}/reject")]
        [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
        public async Task<ActionResult<QuoteDto>> Reject(string quoteNumber, [FromBody] ReviewQuoteRequest request,
            [FromHeader(Name = AgentName.Header)] string? agentName) =>
            await _quotes.RejectAsync(quoteNumber, request, AgentName.Require(agentName));

        /// <summary>R02 — Issues a policy from a valid quote, with exactly the quote's premium.</summary>
        /// <param name="quoteNumber">e.g. Q-000001</param>
        /// <param name="agentName">Agent issuing the policy.</param>
        /// <response code="201">Policy issued. <c>Location</c> points to it.</response>
        /// <response code="400">AGENT_NAME_REQUIRED.</response>
        /// <response code="404">QUOTE_NOT_FOUND.</response>
        /// <response code="409">QUOTE_ALREADY_ISSUED or CONCURRENCY_CONFLICT.</response>
        /// <response code="422">QUOTE_EXPIRED, QUOTE_START_DATE_IN_PAST, QUOTE_REVIEW_PENDING or QUOTE_REJECTED.</response>
        [HttpPost("{quoteNumber}/issue")]
        [ProducesResponseType(typeof(PolicyDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
        public async Task<ActionResult<PolicyDetailDto>> Issue(string quoteNumber,
            [FromHeader(Name = AgentName.Header)] string? agentName)
        {
            var policy = await _quotes.IssueAsync(quoteNumber, AgentName.Require(agentName));
            return CreatedAtAction(nameof(PoliciesController.Get), "Policies", new { policyNumber = policy.PolicyNumber }, policy);
        }
    }
}
