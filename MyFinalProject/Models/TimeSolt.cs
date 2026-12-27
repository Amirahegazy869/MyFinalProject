namespace MyFinalProject.Models
{
    public class TimeSolt
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsBooked { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public Appointment? Appointment { get; set; }

        public void MarkAsBooked()
        {
            if (IsBooked)
                throw new InvalidOperationException("Time slot is already booked.");
            IsBooked = true;

        }
        public void Replease()=>IsBooked= false;
    }
}
