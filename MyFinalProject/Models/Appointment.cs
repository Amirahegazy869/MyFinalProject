namespace MyFinalProject.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int TimeSlotId { get; set; }
        public TimeSolt TimeSlot { get; set; } = null!;
        public void Cancel()
        {
            if (Status  != AppointmentStatus.Booked)
                throw new InvalidOperationException(" only booked appointments can be cancelled.");
            Status = AppointmentStatus.Cancelled;
        }

    }
}
