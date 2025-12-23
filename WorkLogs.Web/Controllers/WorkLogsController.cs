using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using WorkLogs.Web.Models;
using WorkLogs.Web.Services;

namespace WorkLogs.Web.Controllers
{
    public class WorkLogsController : Controller
    {
        private readonly IApiClient _apiClient;
        private readonly IEmailService _emailService;

        public WorkLogsController(IApiClient apiClient, IEmailService emailService)
        {
            _apiClient = apiClient;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Fetch work logs from API
                var response = await _apiClient.GetAsync<WorkLogs.Core.DTOs.PagedResponse<WorkLogs.Core.DTOs.WorkLogEntryListDto>>(
                    "worklogs?pageNumber=1&pageSize=50");

                if (response.Success)
                {
                    // Map DTOs to ViewModels
                    var model = response.Data.Select(dto => new WorkLogViewModel
                    {
                        Id = dto.Id,
                        UserId = dto.UserId,
                        UserName = dto.Username,
                        WorkLogDate = dto.LogDate,
                        Title = dto.Title,
                        IsSent = dto.IsSent,
                        CreatedAt = dto.CreatedAt
                    }).ToList();

                    return View(model);
                }
                else
                {
                    TempData["ErrorMessage"] = response.Message;
                    return View(new System.Collections.Generic.List<WorkLogViewModel>());
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading work logs: {ex.Message}";
                return View(new System.Collections.Generic.List<WorkLogViewModel>());
            }
        }

        public IActionResult Create()
        {
            var model = new WorkLogViewModel
            {
                WorkLogDate = DateTime.Now,
                UserId = 1, // Default user ID (would come from authentication in production)
                Sections = new System.Collections.Generic.List<WorkLogSectionViewModel>()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkLogViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Map ViewModel to DTO
                var dto = new WorkLogs.Core.DTOs.CreateWorkLogEntryDto
                {
                    LogDate = model.WorkLogDate,
                    Title = model.Title,
                    Sections = model.Sections?.Select(s => new WorkLogs.Core.DTOs.CreateWorkLogSectionDto
                    {
                        SectionName = s.SectionName,
                        DisplayOrder = s.DisplayOrder,
                        Items = s.Items?.Select(i => new WorkLogs.Core.DTOs.CreateWorkLogItemDto
                        {
                            Content = i.Content,
                            ContentHtml = i.ContentHtml,
                            DisplayOrder = i.DisplayOrder,
                            ProjectTag = i.ProjectTag,
                            HoursSpent = i.HoursSpent > 0 ? (decimal?)i.HoursSpent : null,
                            Priority = i.Priority
                        }).ToList() ?? new System.Collections.Generic.List<WorkLogs.Core.DTOs.CreateWorkLogItemDto>()
                    }).ToList() ?? new System.Collections.Generic.List<WorkLogs.Core.DTOs.CreateWorkLogSectionDto>()
                };

                // Call API
                var response = await _apiClient.PostAsync<WorkLogs.Core.DTOs.ApiResponse<object>>(
                    $"worklogs?userId={model.UserId}", 
                    dto);

                if (response.Success)
                {
                    TempData["SuccessMessage"] = "Work log created successfully";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = response.Message;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating work log: {ex.Message}";
                return View(model);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                // TODO: Implement API call
                var model = new WorkLogViewModel
                {
                    Id = id,
                    WorkLogDate = DateTime.Now,
                    Sections = new System.Collections.Generic.List<WorkLogSectionViewModel>()
                };
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading work log: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
