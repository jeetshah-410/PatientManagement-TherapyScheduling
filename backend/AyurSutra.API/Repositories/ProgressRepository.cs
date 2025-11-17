using AyurSutra.API.Data;
using AyurSutra.API.Entities;
using AyurSutra.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AyurSutra.API.Repositories
{
    public class ProgressRepository : IProgressRepository
    {
        private readonly ApplicationDbContext _context;

        public ProgressRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProgressRecord> CreateAsync(ProgressRecord record)
        {
            _context.ProgressRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }

        public async Task<IEnumerable<ProgressRecord>> GetByUserAsync(int userId)
        {
            return await _context.ProgressRecords
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }
    }
}
