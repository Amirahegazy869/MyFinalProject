using MyFinalProject.Models;

namespace MyFinalProject.Data
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<List<Doctor>> GetAllWithDetailsAsync();
        Task<Doctor?> GetByIdWithDetailsAsync(int id);
        Task<bool> HasAppointmentsAsync(int doctorId);
        Task<(List<Doctor> items, int totalCount)> GetPagedAsync(
       int? specialtyId, string? search, decimal? maxFee, bool onlyAvailable, int page, int pageSize);
    }
}
