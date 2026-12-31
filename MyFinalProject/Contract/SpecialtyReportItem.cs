namespace MyFinalProject.Contract
{
    public class SpecialtyReportItem
    {
        public string Specialty { get; set; } = string.Empty;
        public int AppointmentsCount { get; set; }
        public int PatientsCount { get; set; }
        public decimal TotalFees { get; set; }


    }
}
