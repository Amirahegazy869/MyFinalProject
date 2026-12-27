using System.ComponentModel.DataAnnotations;

namespace MyFinalProject.Contract
{
    public class CreateTimeSlotRequest 
    {
        [Required]
        public DateTime StartTime { get; set;  }

        [Required]
        public DateTime EndTime { get; set; }
    }
    public class TimeSlotResponse
    {
      public int  Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set;  }
        public bool IsBooked { get; set; }
    }
    public class UpdateTimeSlotRequest
    {
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
    }
}
