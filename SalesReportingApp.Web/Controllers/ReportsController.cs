using Microsoft.AspNetCore.Mvc;
using SalesReportingApp.Domain.DTOs;
using SalesReportingApp.Service.Services;

namespace SalesReportingApp.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(IReportService reportService, ILogger<ReportsController> logger)
        {
            _reportService = reportService;
            _logger = logger;
        }

        [HttpPost("orders")]
        public async Task<IActionResult> GetOrders([FromBody] ReportFilterDto filter)
        {
            try
            {
                var result = await _reportService.GetOrdersAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders");
                return StatusCode(500, new { message = "Error retrieving orders", error = ex.Message });
            }
        }

        [HttpPost("summary")]
        public async Task<IActionResult> GetSummary([FromBody] ReportFilterDto filter)
        {
            try
            {
                var result = await _reportService.GetPaymentSummaryAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving summary");
                return StatusCode(500, new { message = "Error retrieving summary", error = ex.Message });
            }
        }

        [HttpPost("export/excel")]
        public async Task<IActionResult> ExportToExcel([FromBody] ReportFilterDto filter)
        {
            try
            {
                var fileBytes = await _reportService.ExportToExcelAsync(filter);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Orders_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting to Excel");
                return StatusCode(500, new { message = "Error exporting to Excel", error = ex.Message });
            }
        }
    }
}
