using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using MyFinalProject.Context;
using MyFinalProject.Contract;
using MyFinalProject.Models;
namespace MyFinalProject.Data
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<Appointment?> GetByIdWithDetailsAsync(int appointmentId);
        Task<List<Appointment>> GetByPatientAsync(int patientId);
        Task<List<SpecialtyReportItem>> GetReportBySpecialtyAsync();
    }
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        private readonly AppDbcontext _context;
        public AppointmentRepository(AppDbcontext context) : base(context)
        {
            _context = context;
        }
       public async Task<Appointment?> GetByIdWithDetailsAsync(int appointmentId) =>
             await _context.Appointments
                 .Include(a => a.Patient)
                 .Include(a => a.Doctor)
                 .Include(a => a.TimeSlot)
                 .FirstOrDefaultAsync(a => a.Id == appointmentId);
        public async Task<List<Appointment>> GetByPatientAsync(int patientId)
        {
            return await _context.Appointments
                   .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.TimeSlot)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.TimeSlot.StartTime)
                .ToListAsync();
        }
        public async Task<List<SpecialtyReportItem>> GetReportBySpecialtyAsync()
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.Status != AppointmentStatus.Cancelled)
                .GroupBy(a => a.Doctor.Specialty.Name)
                .Select(g => new SpecialtyReportItem
                {
                    Specialty = g.Key,
                    AppointmentsCount = g.Count(),
                    PatientsCount = g.Select(a => a.PatientId).Distinct().Count(),
                    TotalFees = g.Sum(a => a.Doctor.ConsultationFee)
                })
                .OrderByDescending(r => r.AppointmentsCount)
                .ToListAsync();
        }
    }
}