using Azure;
using Microsoft.Identity.Client;
using MyFinalProject.Contract;
using Microsoft.EntityFrameworkCore;
using MyFinalProject.Data;
using MyFinalProject.Models;

namespace MyFinalProject.Services
{
    public enum BookingStatus
    {
        Ok, PatientNotFound, SlotNotFound, SlotTaken, SlotInPast, NotFound, AlreadyCancelled
    }
    public interface IAppointmentService
    {
        Task<(BookingStatus status, AppointmentResponse? appointment)> BookAsync(CreateAppointmentRequest request);
        Task<List<AppointmentResponse>> GetByPatientAsync(int patientId);

        Task<BookingStatus> CancelAsync(int appointmentId);

    }
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointments;
        private readonly IPatientRepository _patients;
        private readonly ITimeSlotRepository _timeSlots;

        public AppointmentService(IAppointmentRepository appointments, IPatientRepository patients, ITimeSlotRepository timeSlots)
        {
            _appointments = appointments;
            _patients = patients;
            _timeSlots = timeSlots;
        }

        public async Task<(BookingStatus status, AppointmentResponse? appointment)> BookAsync(CreateAppointmentRequest request)
        {

            {
                if (await _patients.GetByIdAsync(request.PatientId) is null)
                    return (BookingStatus.PatientNotFound, null);

                var slot = await _timeSlots.GetByIdAsync(request.TimeSlotId);
                if (slot is null)
                    return (BookingStatus.SlotNotFound, null);

                if (slot.StartTime <= DateTime.UtcNow)
                    return (BookingStatus.SlotInPast, null);

                if (slot.IsBooked)
                    return (BookingStatus.SlotTaken, null);

                slot.MarkAsBooked();

                var appointment = new Appointment
                {
                    PatientId = request.PatientId,
                    DoctorId = slot.DoctorId,   // دايماً نفس دكتور الموعد
                    TimeSlotId = slot.Id
                };

                await _appointments.AddAsync(appointment);
                await _appointments.SaveChangesAsync();

                var saved = await _appointments.GetByIdWithDetailsAsync(appointment.Id);
                return (BookingStatus.Ok, ToResponse(saved!));
            }

        }

        public async Task<List<AppointmentResponse>?> GetByPatientAsync(int patientId)
        {
            if (await _patients.GetByIdAsync(patientId) is null)
                return null;

            var items = await _appointments.GetByPatientAsync(patientId);
            return items.Select(ToResponse).ToList();
        }

        public async Task <BookingStatus> CancelAsync(int AppointmentId)
        {
            var appointment = await _appointments.GetByIdWithDetailsAsync(AppointmentId);
            if (appointment is null)
                return BookingStatus.NotFound;

            if (appointment.Status != AppointmentStatus.Booked)
                return BookingStatus.AlreadyCancelled;

            appointment.Cancel();
            appointment.TimeSlot.Replease();   // الموعد يرجع متاح

            await _appointments.SaveChangesAsync();
            return BookingStatus.Ok;

        }
        private static AppointmentResponse ToResponse(Appointment a) => new()
        {
            Id = a.Id,
            Status = a.Status.ToString(),
            CreatedAt = a.CreatedAt,
            PatientId = a.PatientId,
            PatientName = a.Patient.FullName,
            DoctorId = a.DoctorId,
            DoctorName = a.Doctor.FullName,
            StartTime = a.TimeSlot.StartTime,
            EndTime = a.TimeSlot.EndTime
        };
    }
}












