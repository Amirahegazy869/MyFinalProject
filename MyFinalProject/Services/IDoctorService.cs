using MyFinalProject.Contract;
using MyFinalProject.Data;
using MyFinalProject.Models;
namespace MyFinalProject.Services
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllAsync();
        Task<Doctor?> GetByIdAsync(int id);
        Task<DoctorResponse?> CreateAsync(CreateDoctorRequest request);
        Task<DoctorResponse?> UpdateAsync(int id, UpdateDoctorRequest request);
        Task <bool> DeleteAsync(int id);
    }
}