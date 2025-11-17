using AyurSutra.API.Entities;

namespace AyurSutra.API.Services.Interfaces
{
    public interface IProgressService
    {
        Task<ProgressRecord> CreateAsync(ProgressRecord record);
        Task<IEnumerable<ProgressRecord>> GetByUserAsync(int userId);
    }
}
