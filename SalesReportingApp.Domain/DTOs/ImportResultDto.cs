namespace SalesReportingApp.Domain.DTOs
{
    public class ImportResultDto
    {
        public int TotalRecords { get; set; }
        public int SuccessfulRecords { get; set; }
        public int FailedRecords { get; set; }
        public List<string> Errors { get; set; } = new();
        public DateTime ImportedAt { get; set; } = DateTime.UtcNow;
    }
}