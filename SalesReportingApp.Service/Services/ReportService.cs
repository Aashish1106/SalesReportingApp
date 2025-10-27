using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SalesReportingApp.Domain.DTOs;
using SalesReportingApp.Domain.Enums;
using SalesReportingApp.Domain.Interfaces;

namespace SalesReportingApp.Service.Services
{
    public interface IReportService
    {
        Task<PagedResultDto<OrderDto>> GetOrdersAsync(ReportFilterDto filter);
        Task<List<PaymentSummaryDto>> GetPaymentSummaryAsync(ReportFilterDto filter);
        Task<byte[]> ExportToExcelAsync(ReportFilterDto filter);
    }

    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ReportService> _logger;

        public ReportService(
            IUnitOfWork unitOfWork,
            IMemoryCache cache,
            ILogger<ReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
            _logger = logger;
        }

        public async Task<PagedResultDto<OrderDto>> GetOrdersAsync(ReportFilterDto filter)
        {
            try
            {
                var orders = await _unitOfWork.Orders.GetOrdersWithDetailsAsync(
                    filter.StartDate,
                    filter.EndDate,
                    filter.ProductIds,
                    filter.PaymentTypes,
                    filter.PageNumber,
                    filter.PageSize,
                    filter.SearchTerm,
                    filter.SortBy,
                    filter.SortDirection
                );

                var totalCount = await _unitOfWork.Orders.GetFilteredOrderCountAsync(
                    filter.StartDate,
                    filter.EndDate,
                    filter.ProductIds,
                    filter.PaymentTypes,
                    filter.SearchTerm
                );

                var orderDtos = orders.SelectMany(o => o.OrderItems.Select(oi => new OrderDto
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    CustomerName = o.Customer.CustomerName,
                    ProductName = oi.Product.ProductName,
                    Price = oi.Price,
                    Quantity = oi.Quantity,
                    Amount = oi.Amount,
                    PaymentType = o.PaymentType.ToString(),
                    SalePinType = o.SalePinType.ToString()
                })).ToList();

                return new PagedResultDto<OrderDto>
                {
                    Data = orderDtos,
                    TotalRecords = totalCount,
                    PageNumber = filter.PageNumber,
                    PageSize = filter.PageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders");
                throw;
            }
        }

        public async Task<List<PaymentSummaryDto>> GetPaymentSummaryAsync(ReportFilterDto filter)
        {
            try
            {
                var cacheKey = $"PaymentSummary_{filter.StartDate}_{filter.EndDate}_{string.Join(",", filter.ProductIds ?? new List<int>())}";

                if (_cache.TryGetValue(cacheKey, out List<PaymentSummaryDto> cachedSummary))
                {
                    _logger.LogInformation("Returning cached payment summary");
                    return cachedSummary;
                }

                var paymentTotals = await _unitOfWork.Orders.GetPaymentSummaryAsync(
                    filter.StartDate,
                    filter.EndDate,
                    filter.ProductIds
                );

                var totalAmount = paymentTotals.Values.Sum();
                var summary = paymentTotals.Select(pt => new PaymentSummaryDto
                {
                    PaymentType = pt.Key.ToString(),
                    TotalAmount = pt.Value,
                    Percentage = totalAmount > 0 ? Math.Round((pt.Value / totalAmount) * 100, 2) : 0
                }).OrderByDescending(s => s.TotalAmount).ToList();

                // Cache for 5 minutes
                _cache.Set(cacheKey, summary, TimeSpan.FromMinutes(5));

                return summary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating payment summary");
                throw;
            }
        }

        public async Task<byte[]> ExportToExcelAsync(ReportFilterDto filter)
        {
            try
            {
                var orders = await GetOrdersAsync(new ReportFilterDto
                {
                    StartDate = filter.StartDate,
                    EndDate = filter.EndDate,
                    ProductIds = filter.ProductIds,
                    PaymentTypes = filter.PaymentTypes,
                    SearchTerm = filter.SearchTerm,
                    PageNumber = 1,
                    PageSize = int.MaxValue // Get all records
                });

                using var package = new OfficeOpenXml.ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Orders");

                // Headers
                worksheet.Cells[1, 1].Value = "Order ID";
                worksheet.Cells[1, 2].Value = "Date";
                worksheet.Cells[1, 3].Value = "Customer";
                worksheet.Cells[1, 4].Value = "Product";
                worksheet.Cells[1, 5].Value = "Quantity";
                worksheet.Cells[1, 6].Value = "Price";
                worksheet.Cells[1, 7].Value = "Amount";
                worksheet.Cells[1, 8].Value = "Payment Type";

                // Style header
                using (var range = worksheet.Cells[1, 1, 1, 8])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Data
                int row = 2;
                foreach (var order in orders.Data)
                {
                    worksheet.Cells[row, 1].Value = order.OrderId;
                    worksheet.Cells[row, 2].Value = order.OrderDate.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 3].Value = order.CustomerName;
                    worksheet.Cells[row, 4].Value = order.ProductName;
                    worksheet.Cells[row, 5].Value = order.Quantity;
                    worksheet.Cells[row, 6].Value = order.Price;
                    worksheet.Cells[row, 7].Value = order.Amount;
                    worksheet.Cells[row, 8].Value = order.PaymentType;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();

                return package.GetAsByteArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting to Excel");
                throw;
            }
        }
    }
}
