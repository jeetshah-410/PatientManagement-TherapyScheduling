using AyurSutra.API.Entities;
using AyurSutra.API.Repositories.Interfaces;
using AyurSutra.API.Services.Interfaces;

namespace AyurSutra.API.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _repo;

        public SessionService(ISessionRepository repo)
        {
            _repo = repo;
        }

        public async Task<Session> CreateAsync(Session session)
        {
            return await _repo.CreateSessionAsync(session);
        }

        public async Task<IEnumerable<Session>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Session?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Session?> UpdateAsync(int id, Session updated)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Date = updated.Date;
            existing.Status = updated.Status;
            existing.Notes = updated.Notes;
            existing.TherapyId = updated.TherapyId;
            existing.UserId = updated.UserId;

            await _repo.UpdateAsync(existing);
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }
}
