using SalesReportingApp.Domain.Entities;
using SalesReportingApp.Domain.Enums;

namespace SalesReportingApp.Domain.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersWithDetailsAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            List<int>? productIds = null,
            List<int>? paymentTypes = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string sortBy = "OrderDate",
            string sortDirection = "desc");

        Task<int> GetFilteredOrderCountAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            List<int>? productIds = null,
            List<int>? paymentTypes = null,
            string? searchTerm = null);

        Task<Dictionary<PaymentType, decimal>> GetPaymentSummaryAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            List<int>? productIds = null);
    }
}
