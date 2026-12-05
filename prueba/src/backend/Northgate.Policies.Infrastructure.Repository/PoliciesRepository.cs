using Microsoft.EntityFrameworkCore;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Infrastructure.Data;
using Northgate.Policies.Infrastructure.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Infrastructure.Repository
{
    public class PoliciesRepository : IPoliciesRepository
    {
        private readonly NorthgateDbContext _context;

        public PoliciesRepository(NorthgateDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Policy policy) => await _context.Policies.AddAsync(policy);

        public Task<Policy?> GetByNumberAsync(string policyNumber) =>
            _context.Policies
                .Include(p => p.Versions)
                .Include(p => p.Movements)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.PolicyNumber == policyNumber.Trim().ToUpper());

        public async Task<PagedResult<Policy>> SearchAsync(string? search, PolicyStatus? status, DateTime utcNow, int page, int pageSize)
        {
            var query = _context.Policies.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = SearchPatterns.Contains(search);
                query = query.Where(p =>
                    EF.Functions.Like(p.PolicyNumber, pattern, SearchPatterns.Escape) ||
                    EF.Functions.Like(p.BusinessName, pattern, SearchPatterns.Escape));
            }

            // D12: Expired is derived from the stored UTC expiry instant of each policy.
            query = status switch
            {
                PolicyStatus.Cancelled => query.Where(p => p.Status == PolicyStatus.Cancelled),
                PolicyStatus.Expired => query.Where(p => p.Status == PolicyStatus.Active && p.ExpiresAtUtc <= utcNow),
                PolicyStatus.Active => query.Where(p => p.Status == PolicyStatus.Active && p.ExpiresAtUtc > utcNow),
                _ => query
            };

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.IssuedAtUtc).ThenByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(p => p.Versions)
                .AsSplitQuery()
                .ToListAsync();

            return new PagedResult<Policy>(items, page, pageSize, total);
        }
    }
}
