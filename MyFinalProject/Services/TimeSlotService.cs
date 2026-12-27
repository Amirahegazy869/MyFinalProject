using MyFinalProject.Contract;
using Microsoft.EntityFrameworkCore;
using MyFinalProject.Data;
using MyFinalProject.Models;

namespace MyFinalProject.Services
{
    public enum TimeSlotStatus
    {
        Ok, DoctorNotFound, InvalidTime, Overlap, SlotNotFound, Booked
    }

    public interface ITimeSlotService
    {
        Task<List<TimeSlotResponse>?> GetByDoctorAsync(int doctorId, bool onlyAvailable);
        Task<(TimeSlotStatus Status, TimeSlotResponse? Slot)> CreateAsync(int doctorId, CreateTimeSlotRequest request);
        Task<TimeSlotStatus> DeleteAsync(int doctorId, int slotId);
        Task<(TimeSlotStatus Status , TimeSlotResponse? Slot)> UpdateAsync(int doctorId, int slotId, UpdateTimeSlotRequest request);
    }

    public class TimeSlotService : ITimeSlotService
    {
        private readonly ITimeSlotRepository _slots;
        private readonly IDoctorRepository _doctors;

        public TimeSlotService(ITimeSlotRepository slots, IDoctorRepository doctors)
        {
            _slots = slots;
            _doctors = doctors;
        }

        public async Task<List<TimeSlotResponse>?> GetByDoctorAsync(int doctorId, bool onlyAvailable)
        {
            if (await _doctors.GetByIdAsync(doctorId) is null)
                return null;

            var slots = await _slots.GetByDoctorIdAsync(doctorId, onlyAvailable);
            return slots.Select(ToResponse).ToList();
        }

        public async Task<(TimeSlotStatus Status, TimeSlotResponse? Slot)> CreateAsync(
            int doctorId, CreateTimeSlotRequest request)
        {
            if (await _doctors.GetByIdAsync(doctorId) is null)
                return (TimeSlotStatus.DoctorNotFound, null);

            if (request.EndTime <= request.StartTime || request.StartTime <= DateTime.UtcNow)
                return (TimeSlotStatus.InvalidTime, null);

            if (await _slots.HasOverlapAsync(doctorId, request.StartTime, request.EndTime))
                return (TimeSlotStatus.Overlap, null);

            var slot = new TimeSolt
            {
                DoctorId = doctorId,
                StartTime = request.StartTime,
                EndTime = request.EndTime
            };

            await _slots.AddAsync(slot);
            await _slots.SaveChangesAsync();
            return (TimeSlotStatus.Ok, ToResponse(slot));
        }

        public async Task<TimeSlotStatus> DeleteAsync(int doctorId, int slotId)
        {
            var slot = await _slots.GetByIdAsync(slotId);
            if (slot is null || slot.DoctorId != doctorId)
                return TimeSlotStatus.SlotNotFound;

            if (slot.IsBooked)
                return TimeSlotStatus.Booked;

            _slots.Remove(slot);
            await _slots.SaveChangesAsync();
            return TimeSlotStatus.Ok;
        }
        public async Task<(TimeSlotStatus Status, TimeSlotResponse? Slot)> UpdateAsync(int doctorId, int slotId, UpdateTimeSlotRequest request)
        {
            var slot = await _slots.GetByIdAsync(slotId);
            if (slot is null || slot.DoctorId != doctorId)
                return (TimeSlotStatus.SlotNotFound, null);
            if (slot.IsBooked)
                return (TimeSlotStatus.Booked, null);

            if (request.EndTime <= request.StartTime || request.StartTime <= DateTime.UtcNow)
                return (TimeSlotStatus.InvalidTime, null);

            if (await _slots.HasOverlapAsync(doctorId, request.StartTime, request.EndTime, slotId))
                return (TimeSlotStatus.Overlap, null);

            slot.StartTime = request.StartTime;
            slot.EndTime = request.EndTime;

            await _slots.SaveChangesAsync();
            return (TimeSlotStatus.Ok, ToResponse(slot));
        }

        private static TimeSlotResponse ToResponse(TimeSolt t) => new()
        {
            Id = t.Id,
            DoctorId = t.DoctorId,
            StartTime = t.StartTime,
            EndTime = t.EndTime,
            IsBooked = t.IsBooked
        };
    }
}





























