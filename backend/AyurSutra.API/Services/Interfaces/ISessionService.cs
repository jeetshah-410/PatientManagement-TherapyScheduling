using AyurSutra.API.Entities;

namespace AyurSutra.API.Services.Interfaces
{
    public interface ISessionService
    {
        Task<Session> CreateAsync(Session session);
        Task<IEnumerable<Session>> GetAllAsync();
        Task<Session?> GetByIdAsync(int id);
        Task<Session?> UpdateAsync(int id, Session updated);
        Task<bool> DeleteAsync(int id);
    }
}
