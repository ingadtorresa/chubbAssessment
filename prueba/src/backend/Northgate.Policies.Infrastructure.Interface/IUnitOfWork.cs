namespace Northgate.Policies.Infrastructure.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IQuotesRepository Quotes { get; }

        IPoliciesRepository Policies { get; }

        IReviewRulesRepository ReviewRules { get; }

        ISequenceRepository Sequences { get; }

        /// <summary>
        /// Saves all changes in one transaction. Concurrency and unique-constraint conflicts are raised
        /// as a CONCURRENCY_CONFLICT domain error (NFR5).
        /// </summary>
        Task SaveChangesAsync();
    }
}
