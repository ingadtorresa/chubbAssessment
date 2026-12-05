using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Infrastructure.Data;
using Northgate.Policies.Infrastructure.Interface;

namespace Northgate.Policies.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private const int SqliteConstraint = 19;
        private readonly NorthgateDbContext _context;

        public UnitOfWork(NorthgateDbContext context, IQuotesRepository quotes, IPoliciesRepository policies,
            IReviewRulesRepository reviewRules, ISequenceRepository sequences)
        {
            _context = context;
            Quotes = quotes;
            Policies = policies;
            ReviewRules = reviewRules;
            Sequences = sequences;
        }

        public IQuotesRepository Quotes { get; }

        public IPoliciesRepository Policies { get; }

        public IReviewRulesRepository ReviewRules { get; }

        public ISequenceRepository Sequences { get; }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw DomainErrors.ConcurrencyConflict();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: SqliteConstraint })
            {
                // e.g. two concurrent issues of the same quote hit the unique index on Policies.QuoteId.
                throw DomainErrors.ConcurrencyConflict();
            }
        }

        public void Dispose() => GC.SuppressFinalize(this);
    }
}
