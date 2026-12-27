using Microsoft.EntityFrameworkCore;
using MyFinalProject.Context;
using MyFinalProject.Models;
namespace MyFinalProject.Data
{
    public interface ITimeSlotRepository :IRepository<TimeSolt>
    {
        Task<List<TimeSolt>> GetByDoctorIdAsync(int doctorId, bool onlyAvailable);
        Task<bool> HasOverlapAsync(int doctorId, DateTime Start, DateTime End , int ? excludeSlotId = null);
    }
    public class TimeSlotRepository : Repository<TimeSolt> , ITimeSlotRepository 
    {
     public TimeSlotRepository(AppDbcontext context) : base(context) { }

    public async  Task<List<TimeSolt>> GetByDoctorIdAsync(int doctorId , bool onlyAvailable) 
        
        {
            var query = _context.TimeSlots.AsNoTracking().Where(t => t.DoctorId == doctorId);
                if (onlyAvailable);
            query = query.Where(t => !t.IsBooked && t.StartTime > DateTime.UtcNow);

            return await query.OrderBy(t => t.StartTime).ToListAsync();
        }
        public async Task<bool> HasOverlapAsync(int doctorId, DateTime start, DateTime end , int ? excludeSlotId = null) 
        {
            return await _context.TimeSlots.AnyAsync(t => t.DoctorId == doctorId && t.StartTime < end && t.EndTime > start &&
            (excludeSlotId == null || t.Id != excludeSlotId));
        
        }




    }


}
