namespace SalesReportingApp.Domain.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Navigation properties
        public virtual ICollection<Order> Orders { get; set; }
    }
}