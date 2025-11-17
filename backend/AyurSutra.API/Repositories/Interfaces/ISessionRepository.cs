using AyurSutra.API.Entities;

namespace AyurSutra.API.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<Session> CreateSessionAsync(Session session);
        Task<Session?> GetByIdAsync(int id);
        Task<IEnumerable<Session>> GetAllAsync();
        Task UpdateAsync(Session session);
        Task DeleteAsync(int id);
    }
}
