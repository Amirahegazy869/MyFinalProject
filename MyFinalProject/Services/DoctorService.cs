using Microsoft.AspNetCore.Mvc;
using MyFinalProject.Contract;
using MyFinalProject.Data;
using MyFinalProject.Models;
namespace MyFinalProject.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctor;
        private readonly IRepository<Specialty> _specialties;
        public DoctorService(IDoctorRepository doctorRepository, IRepository<Specialty> specialties )
        {
            _doctor = doctorRepository;
            _specialties = specialties;   
        }

      
        public async Task<List<DoctorResponse>> GetAllAsync()
        {
            var doctors = await _doctor .GetAllWithDetailsAsync();
            return doctors.Select(ToResponse).ToList();
        }
        public async Task<DoctorResponse?> GetByIdAsync(int id)
        {
            var doctor = await _doctor.GetByIdWithDetailsAsync(id);
            return doctor != null ? ToResponse(doctor) : null;
        }
       public async Task<DoctorResponse?> CreateAsync(CreateDoctorRequest request)
        {
            var specialty = await _specialties.GetByIdAsync(request.SpecialtyId);
            if (specialty == null)
            {
                return null; // Specialty not found
            }
            var doctor = new Doctor
            {
                FullName = request.FullName,
                ClinicName = request.ClinicName ,
                ConsultationFee = request.ConsultationFee,
                YearsOfExperience = request.YearsOfExperience,
                SpecialtyId = request.SpecialtyId,
                IsActive = true

            };
            await _doctor.AddAsync(doctor);
            await _doctor.SaveChangesAsync();
            var created = await _doctor.GetByIdWithDetailsAsync(doctor.Id);
            return ToResponse(created);
        }
        private static DoctorResponse ToResponse(Doctor doctor)
        {
            return new DoctorResponse
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialty = doctor.Specialty.Name,
                ClinicName = doctor.ClinicName,
                ConsultationFee = doctor.ConsultationFee,
                YearsOfExperience = doctor.YearsOfExperience ,
                IsActive = doctor.IsActive,
                AvailableSlotsCount = doctor.TimeSlots.Count(t => !t.IsBooked && t.StartTime>DateTime.Now) ,
                PatientsCount =doctor .Appointments
                .Where(a=>a.Status!=AppointmentStatus.Cancelled)
                .Select(a=>a.PatientId)
                .Distinct().Count()
            };
        }
        public async Task<DoctorResponse?> UpdateAsync(int id, UpdateDoctorRequest request)
        {
            var doctor = await _doctor.GetByIdWithDetailsAsync(id);
            if (doctor == null)
            {
                return null; // Doctor not found
            }
            var specialty = await _specialties.GetByIdAsync(request.SpecialtyId);
            if (specialty == null)
            {
                return null; // Specialty not found
            }
            doctor.FullName = request.FullName .Trim();
            doctor.ClinicName = request.ClinicName;
            doctor.ConsultationFee = request.ConsultationFee;
            doctor.YearsOfExperience = request.YearsOfExperience;
            doctor.SpecialtyId = request.SpecialtyId;
            doctor.IsActive = request.IsActive;
            await _doctor.SaveChangesAsync();
            var updated = await _doctor.GetByIdWithDetailsAsync(doctor.Id);
            return ToResponse(updated);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _doctor.GetByIdWithDetailsAsync(id);
            if (doctor == null)
            {
                return false; // Doctor not found
            }
            var hasAppointments = await _doctor.HasAppointmentsAsync(id);
            if (hasAppointments)
            {
                return false; // Cannot delete doctor with appointments
            }
            _doctor.Remove(doctor);
            await _doctor.SaveChangesAsync();
            return true;
        }
        public async Task<PagedResilt<DoctorResponse>> GetPagedAsync(DoctorQuery query)
        {
            var (items, TotelCount) = await _doctor.GetPagedAsync(
                query.SpecialtyId, query.Search, query.MaxFee, query.OnlyAvailable, query.Page, query.PageSize);

            return new PagedResilt<DoctorResponse>
            {
                Items = items.Select(ToResponse).ToList(),
                Page = query.Page,
                PageSize = query.PageSize,
                TotelCount = TotelCount
            };
        }
    }
    
    }
