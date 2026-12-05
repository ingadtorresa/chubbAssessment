using Microsoft.EntityFrameworkCore;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Infrastructure.Data;
using Northgate.Policies.Infrastructure.Interface;

namespace Northgate.Policies.Infrastructure.Repository
{
    public class ReviewRulesRepository : IReviewRulesRepository
    {
        private readonly NorthgateDbContext _context;

        public ReviewRulesRepository(NorthgateDbContext context)
        {
            _context = context;
        }

        public async Task<ReviewRuleVersion> GetCurrentAsync() =>
            await _context.ReviewRuleVersions.AsNoTracking().OrderByDescending(r => r.Version).FirstOrDefaultAsync()
            ?? throw new InvalidOperationException("No review rule version exists. The database seed is missing.");

        public async Task<IReadOnlyList<ReviewRuleVersion>> GetAllAsync() =>
            await _context.ReviewRuleVersions.AsNoTracking().OrderByDescending(r => r.Version).ToListAsync();

        public async Task AddAsync(ReviewRuleVersion version) => await _context.ReviewRuleVersions.AddAsync(version);
    }
}
