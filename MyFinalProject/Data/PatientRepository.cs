using Microsoft.EntityFrameworkCore;
using MyFinalProject.Context;

using MyFinalProject.Models;

namespace MyFinalProject.Data
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<Patient> GetByPhoneAsync(string phone);
        Task<bool> HasAppointmentAsync(int patientId);
    }
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(AppDbcontext context) : base(context) { }
        
        public async Task<Patient> GetByPhoneAsync(string phone)
        {
            return await _context.Patients.FirstOrDefaultAsync(p => p.Phone == phone);
        }
        public async Task<bool> HasAppointmentAsync(int patientId)
        {
            return await _context.Appointments.AnyAsync(a => a.PatientId == patientId);
        }
    }
}
