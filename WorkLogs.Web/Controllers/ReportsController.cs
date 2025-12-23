using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WorkLogs.Web.Models;
using WorkLogs.Web.Services;

namespace WorkLogs.Web.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IApiClient _apiClient;
        private readonly IExportService _exportService;

        public ReportsController(IApiClient apiClient, IExportService exportService)
        {
            _apiClient = apiClient;
            _exportService = exportService;
        }

        public IActionResult Index()
        {
            var model = new ReportViewModel
            {
                StartDate = DateTime.Now.AddDays(-30),
                EndDate = DateTime.Now
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Generate(ReportViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            try
            {
                // TODO: Implement report generation
                TempData["SuccessMessage"] = "Report generated successfully";
                return View("Index", model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error generating report: {ex.Message}";
                return View("Index", model);
            }
        }

        public async Task<IActionResult> Export(string format, DateTime startDate, DateTime endDate)
        {
            try
            {
                // TODO: Implement export functionality
                var workLogs = new System.Collections.Generic.List<WorkLogViewModel>();

                byte[] fileContent;
                string contentType;
                string fileName;

                switch (format.ToLower())
                {
                    case "excel":
                        fileContent = await _exportService.ExportToExcelAsync(workLogs);
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        fileName = $"WorkLogs_{DateTime.Now:yyyyMMdd}.xlsx";
                        break;
                    case "pdf":
                        fileContent = await _exportService.ExportToPdfAsync("Work Logs Report", "Work logs content here");
                        contentType = "application/pdf";
                        fileName = $"WorkLogs_{DateTime.Now:yyyyMMdd}.pdf";
                        break;
                    case "csv":
                        fileContent = await _exportService.ExportToCsvAsync(workLogs);
                        contentType = "text/csv";
                        fileName = $"WorkLogs_{DateTime.Now:yyyyMMdd}.csv";
                        break;
                    default:
                        TempData["ErrorMessage"] = "Invalid export format";
                        return RedirectToAction(nameof(Index));
                }

                return File(fileContent, contentType, fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error exporting report: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
