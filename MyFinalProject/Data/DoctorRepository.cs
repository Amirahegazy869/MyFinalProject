using MyFinalProject.Context;
using MyFinalProject.Models;
using Microsoft.EntityFrameworkCore;    

namespace MyFinalProject.Data
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(AppDbcontext context) : base(context) { }

        public async Task<List<Doctor>> GetAllWithDetailsAsync()
        {
            return await _context.Doctors
                .AsNoTracking()
                .Include(d => d.Specialty)
                .Include(d => d.TimeSlots)
                .Include(d => d.Appointments)
                .OrderBy(d => d.FullName)
                .ToListAsync();
        }

        public async Task<Doctor?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Doctors
                .AsNoTracking()
                .Include(d => d.Specialty)
                .Include(d => d.TimeSlots)
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<bool> HasAppointmentsAsync(int doctorId)
        {
            return await _context.Appointments.AnyAsync(a => a.DoctorId == doctorId);
        }
    }
}
