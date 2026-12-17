using MyFinalProject.Contract;
using MyFinalProject.Data;
using MyFinalProject.Models;
namespace MyFinalProject.Services
{
    public interface IPatientService
    {

        Task <List<Patient>> GetAllAsync();
        Task< Patient?> GetByIdAsync(int id);
        Task<patientResponse?> CreateAsync(CreatePatientRequest request);
        Task<patientResponse?> UpdateAsync(int id, UpdatePatientRequest request);
        Task<bool> DeleteAsync(int id);

    }
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patients;
        public PatientService(IPatientRepository patients)
        {
            _patients = patients;
        }
        public async Task<List<Patient>> GetAllAsync()
        {
            return await _patients.GetAllAsync();
        }
        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _patients.GetByIdAsync(id);
        }
        public async Task<patientResponse?> CreateAsync(CreatePatientRequest request)
        {
            var patient = new Patient
            {
                FullName = request.fullName,
                Phone = request.phone,
                Email = request.Email
            };
            await _patients.AddAsync(patient);
            await _patients .SaveChangesAsync();
            return new patientResponse
            {
                Id = patient.Id,
                fullName = patient.FullName,
                phone = patient.Phone,
                Email = patient.Email
            };
        }
        public async Task<patientResponse?> UpdateAsync(int id, UpdatePatientRequest request)
        {
            var patient = await _patients.GetByIdAsync(id);
            if (patient == null)
               return null;
            patient.FullName = request.fullName;
            patient.Email = request.Email;
            patient.Phone = request.phone;
            await _patients.SaveChangesAsync();
            return new patientResponse
            {
                Id = patient.Id,
                fullName = patient.FullName,
                phone = patient.Phone,
                Email = patient.Email
            };
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _patients.GetByIdAsync(id);
            if (patient == null) return false;
            if (await _patients.HasAppointmentAsync(id)) return false; // Prevent deletion if the patient has appointments
            _patients.Remove(patient);
            await _patients.SaveChangesAsync();
            return true;
        }
    }
}
