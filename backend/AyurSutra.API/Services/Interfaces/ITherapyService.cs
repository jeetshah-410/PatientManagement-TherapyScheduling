using AyurSutra.API.Entities;

namespace AyurSutra.API.Services.Interfaces
{
    public interface ITherapyService
    {
        Task<Therapy> CreateTherapyAsync(Therapy therapy);
        Task<IEnumerable<Therapy>> GetAllAsync();
        Task<Therapy?> GetByIdAsync(int id);
        Task<Therapy?> UpdateTherapyAsync(int id, Therapy therapy);
        Task<bool> DeleteTherapyAsync(int id);
    }
}
