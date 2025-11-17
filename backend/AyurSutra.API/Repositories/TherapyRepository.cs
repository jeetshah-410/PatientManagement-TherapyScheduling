using AyurSutra.API.Data;
using AyurSutra.API.Entities;
using AyurSutra.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AyurSutra.API.Repositories
{
    public class TherapyRepository : ITherapyRepository
    {
        private readonly ApplicationDbContext _context;

        public TherapyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Therapy> CreateTherapyAsync(Therapy therapy)
        {
            _context.Therapies.Add(therapy);
            await _context.SaveChangesAsync();
            return therapy;
        }

        public async Task<Therapy?> GetTherapyByIdAsync(int id)
        {
            return await _context.Therapies.FindAsync(id);
        }

        public async Task<IEnumerable<Therapy>> GetAllTherapiesAsync()
        {
            return await _context.Therapies.ToListAsync();
        }

        public async Task UpdateTherapyAsync(Therapy therapy)
        {
            _context.Therapies.Update(therapy);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTherapyAsync(int id)
        {
            var entity = await _context.Therapies.FindAsync(id);
            if (entity != null)
            {
                _context.Therapies.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
