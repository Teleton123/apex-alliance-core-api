using ApexAlliance.PPC.Enums;

namespace ApexAlliance.PPC.DTOs
{
    public class PPCSaveReportDto
    {
        public string FileUrl { get; set; }
        public PPCReportType ReportType { get; set; }
        public int UserId { get; set; }
        public string ReportFileName { get; set; }
    }
}
