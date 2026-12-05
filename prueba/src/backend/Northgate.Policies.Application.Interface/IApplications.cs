using Northgate.Policies.Application.DTO;

namespace Northgate.Policies.Application.Interface
{
    public interface IQuotesApplication
    {
        Task<QuoteDto> CreateAsync(CreateQuoteRequest request, string agent);

        Task<QuoteDto> GetAsync(string quoteNumber);

        Task<PagedResultDto<QuoteSummaryDto>> SearchAsync(string? search, string? status, int page, int pageSize);

        Task<QuoteDto> ApproveAsync(string quoteNumber, ReviewQuoteRequest request, string agent);

        Task<QuoteDto> RejectAsync(string quoteNumber, ReviewQuoteRequest request, string agent);

        Task<PolicyDetailDto> IssueAsync(string quoteNumber, string agent);
    }

    public interface IPoliciesApplication
    {
        Task<PolicyDetailDto> GetAsync(string policyNumber);

        Task<PagedResultDto<PolicySummaryDto>> SearchAsync(string? search, string? status, int page, int pageSize);

        Task<PolicyDetailDto> EndorseAsync(string policyNumber, EndorsePolicyRequest request, string agent);

        Task<PolicyDetailDto> CancelAsync(string policyNumber, CancelPolicyRequest request, string agent);
    }

    public interface IReviewRuleApplication
    {
        Task<ReviewRuleDto> GetCurrentAsync();

        Task<IReadOnlyList<ReviewRuleDto>> GetVersionsAsync();

        Task<ReviewRuleDto> ChangeAsync(ChangeReviewRuleRequest request, string agent);
    }

    public interface ICatalogsApplication
    {
        CatalogsDto Get();
    }
}
