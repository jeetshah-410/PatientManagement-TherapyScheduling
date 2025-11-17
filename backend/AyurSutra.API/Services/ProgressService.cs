using AyurSutra.API.Entities;
using AyurSutra.API.Repositories.Interfaces;
using AyurSutra.API.Services.Interfaces;

namespace AyurSutra.API.Services
{
    public class ProgressService : IProgressService
    {
        private readonly IProgressRepository _repo;

        public ProgressService(IProgressRepository repo)
        {
            _repo = repo;
        }

        public async Task<ProgressRecord> CreateAsync(ProgressRecord record)
        {
            return await _repo.CreateAsync(record);
        }

        public async Task<IEnumerable<ProgressRecord>> GetByUserAsync(int userId)
        {
            return await _repo.GetByUserAsync(userId);
        }
    }
}
