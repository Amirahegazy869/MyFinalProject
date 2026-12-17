using MyFinalProject.Models;

namespace MyFinalProject.Data
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
     Task<List<Doctor>> GetAllWithDetailsAsync();  
    Task <Doctor?> GetByIdWithDetailsAsync(int id);
    Task <bool> HasAppointmentsAsync(int doctorId);

}
}
