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
        public async Task<(List<Doctor> items, int totalCount)> GetPagedAsync(
         int? specialtyId, string? search, decimal? maxFee, bool onlyAvailable, int page, int pageSize)
        {
            var query = _context.Doctors
                .AsNoTracking()
                .Include(d => d.Specialty)
                .Include(d => d.TimeSlots)
                .Include(d => d.Appointments)
                .AsQueryable();

            // كل فلتر بيتضاف بس لو العميل بعته
            if (specialtyId.HasValue)
                query = query.Where(d => d.SpecialtyId == specialtyId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(d => d.FullName.Contains(search) || d.ClinicName.Contains(search));

            if (maxFee.HasValue)
                query = query.Where(d => d.ConsultationFee <= maxFee.Value);

            if (onlyAvailable)
                query = query.Where(d => d.TimeSlots.Any(t => !t.IsBooked && t.StartTime > DateTime.UtcNow));

            // العدد الكلي بعد الفلاتر وقبل التقسيم لصفحات
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(d => d.FullName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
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
