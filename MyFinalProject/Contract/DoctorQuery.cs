using System.ComponentModel.DataAnnotations;
using MyFinalProject.Models;
namespace MyFinalProject.Contract
{
    public class DoctorQuery
    {
        public int? SpecialtyId { get; set; }
        public string? Search { get; set; }
        public decimal? MaxFee { get; set; }
        public bool OnlyAvailable { get; set; }

        [Range(1, int.MaxValue)]
        public int Page { get; set; }
        [Range(1, 50)]
        public int PageSize { get; set; }

    }

    public class PagedResilt<T>
    {
        public List<T> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }

        public int TotelCount { get; set; }
        public int TotelPages => (int) Math.Ceiling(TotelCount / (double) PageSize);

    }
}
