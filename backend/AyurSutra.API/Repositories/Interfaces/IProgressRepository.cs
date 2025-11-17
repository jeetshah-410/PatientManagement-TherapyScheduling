using AyurSutra.API.Entities;

namespace AyurSutra.API.Repositories.Interfaces
{
    public interface IProgressRepository
    {
        Task<ProgressRecord> CreateAsync(ProgressRecord record);
        Task<IEnumerable<ProgressRecord>> GetByUserAsync(int userId);
    }
}
