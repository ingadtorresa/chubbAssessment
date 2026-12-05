using Microsoft.AspNetCore.Mvc;
using Northgate.Policies.Application.DTO;
using Northgate.Policies.Application.Interface;
using Northgate.Policies.Services.WebApi.Modules.Agent;

namespace Northgate.Policies.Services.WebApi.Controllers
{
    /// <summary>R07 — The rule that decides which quotes require review. Versioned and append-only.</summary>
    [ApiController]
    [Route("api/review-rule")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError, "application/problem+json")]
    public class ReviewRuleController : ControllerBase
    {
        private readonly IReviewRuleApplication _reviewRule;

        public ReviewRuleController(IReviewRuleApplication reviewRule)
        {
            _reviewRule = reviewRule;
        }

        /// <summary>The review rule in force, with a human-readable description.</summary>
        /// <response code="200">The latest version.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ReviewRuleDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ReviewRuleDto>> GetCurrent() => await _reviewRule.GetCurrentAsync();

        /// <summary>Every version of the review rule, newest first (who, when and why).</summary>
        /// <response code="200">All versions.</response>
        [HttpGet("versions")]
        [ProducesResponseType(typeof(IReadOnlyList<ReviewRuleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ReviewRuleDto>>> GetVersions() =>
            Ok(await _reviewRule.GetVersionsAsync());

        /// <summary>Changes the review rule by creating a new version. Existing quotes keep their result.</summary>
        /// <param name="request">New thresholds, high-risk business types and reason.</param>
        /// <param name="agentName">Agent changing the rule.</param>
        /// <response code="201">New version in force.</response>
        /// <response code="400">VALIDATION_FAILED or AGENT_NAME_REQUIRED.</response>
        /// <response code="409">CONCURRENCY_CONFLICT (another change was saved first).</response>
        [HttpPut]
        [ProducesResponseType(typeof(ReviewRuleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        public async Task<ActionResult<ReviewRuleDto>> Change([FromBody] ChangeReviewRuleRequest request,
            [FromHeader(Name = AgentName.Header)] string? agentName)
        {
            var version = await _reviewRule.ChangeAsync(request, AgentName.Require(agentName));
            return CreatedAtAction(nameof(GetCurrent), null, version);
        }
    }
}
