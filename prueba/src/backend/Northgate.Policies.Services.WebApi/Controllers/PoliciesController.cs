using Microsoft.AspNetCore.Mvc;
using Northgate.Policies.Application.DTO;
using Northgate.Policies.Application.Interface;
using Northgate.Policies.Services.WebApi.Modules.Agent;

namespace Northgate.Policies.Services.WebApi.Controllers
{
    /// <summary>Policies: search (R06), history (R05), endorsements (R03) and cancellation (R04).</summary>
    [ApiController]
    [Route("api/policies")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError, "application/problem+json")]
    public class PoliciesController : ControllerBase
    {
        private readonly IPoliciesApplication _policies;

        public PoliciesController(IPoliciesApplication policies)
        {
            _policies = policies;
        }

        /// <summary>R06 — Searches policies by number or business name, filtered by status, newest first.</summary>
        /// <param name="search">Partial, case-insensitive match on policy number or business name.</param>
        /// <param name="status">Active, Cancelled or Expired.</param>
        /// <param name="page">Page number, from 1.</param>
        /// <param name="pageSize">1 to 50.</param>
        /// <response code="200">A page of policies (empty when nothing matches).</response>
        /// <response code="400">VALIDATION_FAILED: invalid status, page or pageSize.</response>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<PolicySummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        public async Task<ActionResult<PagedResultDto<PolicySummaryDto>>> Search(
            [FromQuery] string? search, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
            await _policies.SearchAsync(search, status, page, pageSize);

        /// <summary>R05 — Gets a policy with its versions, premium movements (who, when, why) and premium in force.</summary>
        /// <param name="policyNumber">e.g. NGC-2026-000001</param>
        /// <response code="200">The policy and its history.</response>
        /// <response code="404">POLICY_NOT_FOUND.</response>
        [HttpGet("{policyNumber}")]
        [ProducesResponseType(typeof(PolicyDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<PolicyDetailDto>> Get(string policyNumber) => await _policies.GetAsync(policyNumber);

        /// <summary>R03 — Changes the insured value of an active policy from an effective date.</summary>
        /// <remarks>
        /// Records a new version and a premium movement prorated by the days remaining (it may be 0.00).
        /// An increase that would require review under the rule in force is rejected (ENDORSEMENT_REQUIRES_REVIEW).
        /// </remarks>
        /// <param name="policyNumber">e.g. NGC-2026-000001</param>
        /// <param name="request">New insured value, effective date and reason.</param>
        /// <param name="agentName">Agent making the change.</param>
        /// <response code="201">Endorsement recorded; returns the updated policy.</response>
        /// <response code="400">VALIDATION_FAILED or AGENT_NAME_REQUIRED.</response>
        /// <response code="404">POLICY_NOT_FOUND.</response>
        /// <response code="409">POLICY_NOT_ACTIVE or CONCURRENCY_CONFLICT.</response>
        /// <response code="422">EFFECTIVE_DATE_IN_PAST, EFFECTIVE_DATE_OUTSIDE_TERM, EFFECTIVE_DATE_BEFORE_LAST_CHANGE,
        /// INSURED_VALUE_UNCHANGED or ENDORSEMENT_REQUIRES_REVIEW.</response>
        [HttpPost("{policyNumber}/endorsements")]
        [ProducesResponseType(typeof(PolicyDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
        public async Task<ActionResult<PolicyDetailDto>> Endorse(string policyNumber, [FromBody] EndorsePolicyRequest request,
            [FromHeader(Name = AgentName.Header)] string? agentName)
        {
            var policy = await _policies.EndorseAsync(policyNumber, request, AgentName.Require(agentName));
            return CreatedAtAction(nameof(Get), new { policyNumber = policy.PolicyNumber }, policy);
        }

        /// <summary>R04 — Cancels an active policy from an effective date.</summary>
        /// <remarks>
        /// Records a refund of the premium in force prorated by the days remaining. The policy becomes Cancelled
        /// immediately and can no longer be endorsed.
        /// </remarks>
        /// <param name="policyNumber">e.g. NGC-2026-000001</param>
        /// <param name="request">Effective date and reason.</param>
        /// <param name="agentName">Agent cancelling the policy.</param>
        /// <response code="201">Cancellation recorded; returns the updated policy.</response>
        /// <response code="400">VALIDATION_FAILED or AGENT_NAME_REQUIRED.</response>
        /// <response code="404">POLICY_NOT_FOUND.</response>
        /// <response code="409">POLICY_NOT_ACTIVE or CONCURRENCY_CONFLICT.</response>
        /// <response code="422">EFFECTIVE_DATE_IN_PAST, EFFECTIVE_DATE_OUTSIDE_TERM or EFFECTIVE_DATE_BEFORE_LAST_CHANGE.</response>
        [HttpPost("{policyNumber}/cancellation")]
        [ProducesResponseType(typeof(PolicyDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
        public async Task<ActionResult<PolicyDetailDto>> Cancel(string policyNumber, [FromBody] CancelPolicyRequest request,
            [FromHeader(Name = AgentName.Header)] string? agentName)
        {
            var policy = await _policies.CancelAsync(policyNumber, request, AgentName.Require(agentName));
            return CreatedAtAction(nameof(Get), new { policyNumber = policy.PolicyNumber }, policy);
        }
    }
}
