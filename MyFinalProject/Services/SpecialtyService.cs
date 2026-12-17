using MyFinalProject.Contract;
using MyFinalProject.Data;
using MyFinalProject.Models;

namespace MyFinalProject.Services
{
    public class SpecialtyService : ISpecialtyService
    {

        private readonly IRepository<Specialty> _repo;

        public SpecialtyService(IRepository<Specialty> repo) => _repo = repo;

        public async Task<List<SpecialtyResponse>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.OrderBy(s => s.Name).Select(ToResponse).ToList();
        }

        public async Task<SpecialtyResponse?> GetByIdAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            return item is null ? null : ToResponse(item);
        }

        public async Task<SpecialtyResponse?> CreateAsync(CreateSpecialtyRequest request)
        {
            var name = request.Name.Trim();

            var all = await _repo.GetAllAsync();
            if (all.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                return null;

            var specialty = new Specialty { Name = name };
            await _repo.AddAsync(specialty);
            await _repo.SaveChangesAsync();
            return ToResponse(specialty);
        }

        private static SpecialtyResponse ToResponse(Specialty s) => new() { Id = s.Id, Name = s.Name };
    }
}
