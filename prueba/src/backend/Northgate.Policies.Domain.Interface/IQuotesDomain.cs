using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Domain.Interface
{
    public sealed record CreateQuoteCommand(
        string BusinessName,
        BusinessType BusinessType,
        decimal InsuredValue,
        DateOnly StartDate,
        string Jurisdiction);

    public interface IQuotesDomain
    {
        /// <summary>R01.</summary>
        Task<Quote> CreateAsync(CreateQuoteCommand command, string agent);

        Task<Quote> GetAsync(string quoteNumber);

        /// <summary>R06 / R07: list of quotes.</summary>
        Task<PagedResult<Quote>> SearchAsync(string? search, QuoteStatus? status, int page, int pageSize);

        /// <summary>R07.</summary>
        Task<Quote> ApproveAsync(string quoteNumber, string comment, string agent);

        /// <summary>R07.</summary>
        Task<Quote> RejectAsync(string quoteNumber, string comment, string agent);

        /// <summary>R02.</summary>
        Task<Policy> IssueAsync(string quoteNumber, string agent);
    }
}
