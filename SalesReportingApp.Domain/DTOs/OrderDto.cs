using SalesReportingApp.Domain.Enums;

namespace SalesReportingApp.Domain.DTOs
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; }
        public string SalePinType { get; set; }
    }
}