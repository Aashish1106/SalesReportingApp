using Microsoft.EntityFrameworkCore;
using SalesReportingApp.Domain.Entities;
using SalesReportingApp.Domain.Enums;
using SalesReportingApp.Domain.Interfaces;
using SalesReportingApp.Repository.Data;

namespace SalesReportingApp.Repository.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetOrdersWithDetailsAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            List<int> productIds = null,
            List<int> paymentTypes = null,
            int pageNumber = 1,
            int pageSize = 10,
            string searchTerm = null,
            string sortBy = "OrderDate",
            string sortDirection = "desc")
        {
            var query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .AsQueryable();

            // Apply filters
            query = ApplyFilters(query, startDate, endDate, productIds, paymentTypes, searchTerm);

            // Apply sorting
            query = ApplySorting(query, sortBy, sortDirection);

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetFilteredOrderCountAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            List<int> productIds = null,
            List<int> paymentTypes = null,
            string searchTerm = null)
        {
            var query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .AsQueryable();

            query = ApplyFilters(query, startDate, endDate, productIds, paymentTypes, searchTerm);

            return await query.CountAsync();
        }

        public async Task<Dictionary<PaymentType, decimal>> GetPaymentSummaryAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            List<int> productIds = null)
        {
            var query = _context.Orders.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(o => o.OrderDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.OrderDate <= endDate.Value);

            if (productIds != null && productIds.Any())
            {
                query = query.Where(o => o.OrderItems.Any(oi => productIds.Contains(oi.ProductId)));
            }

            return await query
                .GroupBy(o => o.PaymentType)
                .Select(g => new { PaymentType = g.Key, Total = g.Sum(o => o.TotalAmount) })
                .ToDictionaryAsync(x => x.PaymentType, x => x.Total);
        }

        private IQueryable<Order> ApplyFilters(
            IQueryable<Order> query,
            DateTime? startDate,
            DateTime? endDate,
            List<int> productIds,
            List<int> paymentTypes,
            string searchTerm)
        {
            if (startDate.HasValue)
                query = query.Where(o => o.OrderDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.OrderDate <= endDate.Value);

            if (productIds != null && productIds.Any())
                query = query.Where(o => o.OrderItems.Any(oi => productIds.Contains(oi.ProductId)));

            if (paymentTypes != null && paymentTypes.Any())
            {
                var paymentEnums = paymentTypes.Select(pt => (PaymentType)pt).ToList();
                query = query.Where(o => paymentEnums.Contains(o.PaymentType));
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(o =>
                    o.Customer.CustomerName.Contains(searchTerm) ||
                    o.OrderItems.Any(oi => oi.Product.ProductName.Contains(searchTerm)));
            }

            return query;
        }

        private IQueryable<Order> ApplySorting(IQueryable<Order> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection.ToLower() == "desc";

            return sortBy.ToLower() switch
            {
                "orderdate" => isDescending ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
                "totalamount" => isDescending ? query.OrderByDescending(o => o.TotalAmount) : query.OrderBy(o => o.TotalAmount),
                "customer" => isDescending ? query.OrderByDescending(o => o.Customer.CustomerName) : query.OrderBy(o => o.Customer.CustomerName),
                _ => query.OrderByDescending(o => o.OrderDate)
            };
        }
    }
}