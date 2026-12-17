using System.ComponentModel.DataAnnotations;

namespace MyFinalProject.Contract
{
    public class CreateSpecialtyRequest
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }

    public class SpecialtyResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
