namespace SalesReportingApp.Domain.DTOs
{
    public class ReportFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<int> ProductIds { get; set; }
        public List<int> PaymentTypes { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public string SortBy { get; set; } = "OrderDate";
        public string SortDirection { get; set; } = "desc";
    }
}