using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WorkLogs.Web.Models;
using WorkLogs.Web.Services;

namespace WorkLogs.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IApiClient _apiClient;

        public HomeController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var model = new DashboardViewModel
                {
                    TodayDate = DateTime.Now,
                    RecentWorkLogs = new System.Collections.Generic.List<WorkLogViewModel>(),
                    TotalWorkLogs = 0,
                    TotalSections = 0,
                    TotalItems = 0,
                    ActiveUsers = 0
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading dashboard: {ex.Message}";
                return View(new DashboardViewModel());
            }
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(string message = null)
        {
            var model = new ErrorViewModel
            {
                RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                ErrorMessage = message ?? TempData["ErrorMessage"]?.ToString()
            };
            return View(model);
        }
    }
}
