using System.ComponentModel.DataAnnotations;

namespace MyFinalProject.Contract
{

    public class CreateDoctorRequest
    {
        [Required, StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string ClinicName { get; set; } = string.Empty;

        [Range(0.01, 100000)]
        public decimal ConsultationFee { get; set; }

        [Range(0, 70)]
        public int YearsOfExperience { get; set; }

        [Range(1, int.MaxValue)]
        public int SpecialtyId { get; set; }
    }
    public class UpdateDoctorRequest : CreateDoctorRequest
    {
         public bool IsActive { get; set; } = true;
    }
    public class DoctorResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
        public decimal ConsultationFee { get; set; }
        public int YearsOfExperience { get; set; }
        public bool IsActive { get; set; }
        public int AvailableSlotsCount { get; set; }
        public int PatientsCount { get; set; }
    }
}
