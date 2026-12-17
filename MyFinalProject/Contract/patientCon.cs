using System.ComponentModel.DataAnnotations;

namespace MyFinalProject.Contract
{
    public class CreatePatientRequest
    {
        [Required]
        public string fullName { get; set; } = string.Empty;
        [Required, MaxLength(15)]
        public string phone { get; set; } = string.Empty;
        [EmailAddress]
        public string? Email { get; set; } = string.Empty;
    }
    public class UpdatePatientRequest : CreatePatientRequest
    {
        public bool IsActive { get; set; } = true;
    }
    public class patientResponse
    {
        public int Id { get; set; }
        public string fullName { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;


    }
}
