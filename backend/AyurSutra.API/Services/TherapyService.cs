using AyurSutra.API.Entities;
using AyurSutra.API.Repositories.Interfaces;
using AyurSutra.API.Services.Interfaces;

namespace AyurSutra.API.Services
{
    public class TherapyService : ITherapyService
    {
        private readonly ITherapyRepository _repository;

        public TherapyService(ITherapyRepository repository)
        {
            _repository = repository;
        }

        public async Task<Therapy> CreateTherapyAsync(Therapy therapy)
        {
            return await _repository.CreateTherapyAsync(therapy);
        }

        public async Task<IEnumerable<Therapy>> GetAllAsync()
        {
            return await _repository.GetAllTherapiesAsync();
        }

        public async Task<Therapy?> GetByIdAsync(int id)
        {
            return await _repository.GetTherapyByIdAsync(id);
        }

        public async Task<Therapy?> UpdateTherapyAsync(int id, Therapy therapy)
        {
            var existing = await _repository.GetTherapyByIdAsync(id);
            if (existing == null) return null;

            existing.Name = therapy.Name;
            existing.Description = therapy.Description;
            existing.Cost = therapy.Cost;

            await _repository.UpdateTherapyAsync(existing);
            return existing;
        }

        public async Task<bool> DeleteTherapyAsync(int id)
        {
            var existing = await _repository.GetTherapyByIdAsync(id);
            if (existing == null) return false;

            await _repository.DeleteTherapyAsync(id);
            return true;
        }
    }
}
