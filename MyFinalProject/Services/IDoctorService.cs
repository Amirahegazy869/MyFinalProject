using MyFinalProject.Contract;
using MyFinalProject.Data;
using MyFinalProject.Models;
namespace MyFinalProject.Services
{
    public interface IDoctorService
    {
        Task<List<DoctorResponse>> GetAllAsync();
        Task<DoctorResponse?> GetByIdAsync(int id);
        Task<DoctorResponse?> CreateAsync(CreateDoctorRequest request);
        Task<DoctorResponse?> UpdateAsync(int id, UpdateDoctorRequest request);
        Task <bool> DeleteAsync(int id);
        Task<PagedResilt<DoctorResponse>> GetPagedAsync(DoctorQuery query);
    }
}