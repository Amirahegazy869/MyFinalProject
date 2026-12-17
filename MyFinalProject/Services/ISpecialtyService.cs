using MyFinalProject.Contract;

namespace MyFinalProject.Services
{
    public interface ISpecialtyService
    {
        Task<List<SpecialtyResponse>> GetAllAsync();
        Task<SpecialtyResponse?> GetByIdAsync(int id);
        Task<SpecialtyResponse?> CreateAsync(CreateSpecialtyRequest request);

    }
}