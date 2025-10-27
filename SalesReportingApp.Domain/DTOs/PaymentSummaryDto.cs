namespace SalesReportingApp.Domain.DTOs
{
    public class PaymentSummaryDto
    {
        public string PaymentType { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
    }
}
