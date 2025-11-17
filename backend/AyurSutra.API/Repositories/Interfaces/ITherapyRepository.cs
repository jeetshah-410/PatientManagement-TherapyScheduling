using AyurSutra.API.Entities;

namespace AyurSutra.API.Repositories.Interfaces
{
    public interface ITherapyRepository
    {
        Task<Therapy> CreateTherapyAsync(Therapy therapy);
        Task<Therapy?> GetTherapyByIdAsync(int id);
        Task<IEnumerable<Therapy>> GetAllTherapiesAsync();
        Task UpdateTherapyAsync(Therapy therapy);
        Task DeleteTherapyAsync(int id);
    }
}
