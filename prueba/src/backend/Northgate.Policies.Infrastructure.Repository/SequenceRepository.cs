using Microsoft.EntityFrameworkCore;
using Northgate.Policies.Infrastructure.Data;
using Northgate.Policies.Infrastructure.Interface;

namespace Northgate.Policies.Infrastructure.Repository
{
    public class SequenceRepository : ISequenceRepository
    {
        private readonly NorthgateDbContext _context;

        public SequenceRepository(NorthgateDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Atomic increment in a single statement (SQLite serializes writes), so two requests never get the same
        /// number. It runs outside the business transaction: a failed save leaves a gap, which is acceptable.
        /// </summary>
        public async Task<long> NextValueAsync(string sequenceName)
        {
            var values = await _context.Database
                .SqlQuery<long>($"UPDATE Sequences SET Value = Value + 1 WHERE Name = {sequenceName} RETURNING Value AS Value")
                .ToListAsync();

            return values.Count == 1
                ? values[0]
                : throw new InvalidOperationException($"Sequence '{sequenceName}' does not exist.");
        }
    }
}
