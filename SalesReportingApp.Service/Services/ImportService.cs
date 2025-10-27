using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using SalesReportingApp.Domain.DTOs;
using SalesReportingApp.Domain.Entities;
using SalesReportingApp.Domain.Enums;
using SalesReportingApp.Domain.Interfaces;

namespace SalesReportingApp.Service.Services
{
    public interface IImportService
    {
        Task<ImportResultDto> ImportFromExcelAsync(Stream fileStream);
    }

    public class ImportService : IImportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ImportService> _logger;

        public ImportService(IUnitOfWork unitOfWork, ILogger<ImportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public async Task<ImportResultDto> ImportFromExcelAsync(Stream fileStream)
        {
            var result = new ImportResultDto();

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                using var package = new ExcelPackage(fileStream);
                var worksheet = package.Workbook.Worksheets[0];
                var rowCount = worksheet.Dimension?.Rows ?? 0;

                result.TotalRecords = rowCount - 1; // Excluding header

                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        var orderData = ExtractOrderData(worksheet, row);

                        if (ValidateOrderData(orderData, out var validationErrors))
                        {
                            await SaveOrderAsync(orderData);
                            result.SuccessfulRecords++;
                        }
                        else
                        {
                            result.FailedRecords++;
                            result.Errors.Add($"Row {row}: {string.Join(", ", validationErrors)}");
                            _logger.LogWarning($"Validation failed for row {row}: {string.Join(", ", validationErrors)}");
                        }
                    }
                    catch (Exception ex)
                    {
                        result.FailedRecords++;
                        result.Errors.Add($"Row {row}: {ex.Message}");
                        _logger.LogError(ex, $"Error processing row {row}");
                    }
                }

                await _unitOfWork.CommitTransactionAsync();
                _logger.LogInformation($"Import completed: {result.SuccessfulRecords} successful, {result.FailedRecords} failed");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Import failed");
                result.Errors.Add($"Import failed: {ex.Message}");
            }

            return result;
        }

        private OrderDataModel ExtractOrderData(ExcelWorksheet worksheet, int row)
        {
            return new OrderDataModel
            {
                OrderDate = worksheet.Cells[row, 1].GetValue<DateTime>(),
                CustomerName = worksheet.Cells[row, 2].GetValue<string>(),
                CustomerEmail = worksheet.Cells[row, 3].GetValue<string>(),
                CustomerPhone = worksheet.Cells[row, 4].GetValue<string>(),
                ProductName = worksheet.Cells[row, 5].GetValue<string>(),
                Quantity = worksheet.Cells[row, 6].GetValue<int>(),
                Price = worksheet.Cells[row, 7].GetValue<decimal>(),
                PaymentTypeCode = worksheet.Cells[row, 8].GetValue<int>(),
                SalePinTypeCode = worksheet.Cells[row, 9].GetValue<int>()
            };
        }

        private bool ValidateOrderData(OrderDataModel data, out List<string> errors)
        {
            errors = new List<string>();

            if (data.OrderDate == default)
                errors.Add("Invalid or missing order date");

            if (string.IsNullOrWhiteSpace(data.CustomerName))
                errors.Add("Customer name is required");

            if (string.IsNullOrWhiteSpace(data.ProductName))
                errors.Add("Product name is required");

            if (data.Quantity <= 0)
                errors.Add("Quantity must be greater than zero");

            if (data.Price <= 0)
                errors.Add("Price must be greater than zero");

            if (!Enum.IsDefined(typeof(PaymentType), data.PaymentTypeCode))
                errors.Add("Invalid payment type code");

            if (!Enum.IsDefined(typeof(SalePinType), data.SalePinTypeCode))
                errors.Add("Invalid sale pin type code");

            return errors.Count == 0;
        }

        private async Task SaveOrderAsync(OrderDataModel data)
        {
            // Get or create customer
            var customers = await _unitOfWork.Customers.FindAsync(c => c.CustomerName == data.CustomerName);
            var customer = customers.FirstOrDefault();

            if (customer == null)
            {
                customer = new Customer
                {
                    CustomerName = data.CustomerName,
                    Email = data.CustomerEmail,
                    Phone = data.CustomerPhone
                };
                await _unitOfWork.Customers.AddAsync(customer);
                await _unitOfWork.SaveChangesAsync();
            }

            // Get or create product
            var product = await _unitOfWork.Products.GetByNameAsync(data.ProductName);
            if (product == null)
            {
                product = new Product
                {
                    ProductName = data.ProductName,
                    Description = string.Empty
                };
                await _unitOfWork.Products.AddAsync(product);
                await _unitOfWork.SaveChangesAsync();
            }

            // Create order
            var amount = data.Price * data.Quantity;
            var order = new Order
            {
                OrderDate = data.OrderDate,
                CustomerId = customer.CustomerId,
                TotalAmount = amount,
                PaymentType = (PaymentType)data.PaymentTypeCode,
                SalePinType = (SalePinType)data.SalePinTypeCode
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            // Create order item
            var orderItem = new OrderItem
            {
                OrderId = order.OrderId,
                ProductId = product.ProductId,
                Quantity = data.Quantity,
                Price = data.Price,
                Amount = amount
            };

            await _unitOfWork.SaveChangesAsync();
        }

        private class OrderDataModel
        {
            public DateTime OrderDate { get; set; }
            public string CustomerName { get; set; }
            public string CustomerEmail { get; set; }
            public string CustomerPhone { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public int PaymentTypeCode { get; set; }
            public int SalePinTypeCode { get; set; }
        }
    }
}