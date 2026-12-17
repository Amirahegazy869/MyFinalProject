namespace MyFinalProject.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
        public decimal ConsultationFee { get; set; }
        public int YearsOfExperience { get; set; }
        public bool IsActive { get; set; } = true;

        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; } = null!;

        public ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();




    }
}
