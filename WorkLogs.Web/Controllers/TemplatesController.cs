using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using WorkLogs.Web.Models;
using WorkLogs.Web.Services;

namespace WorkLogs.Web.Controllers
{
    public class TemplatesController : Controller
    {
        private readonly IApiClient _apiClient;

        public TemplatesController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Fetch templates from API
                var response = await _apiClient.GetAsync<WorkLogs.Core.DTOs.ApiResponse<System.Collections.Generic.List<WorkLogs.Core.DTOs.TemplateListDto>>>(
                    "templates?userId=1&includeSystem=true");

                if (response.Success)
                {
                    // Map DTOs to ViewModels
                    var model = response.Data.Select(dto => new TemplateViewModel
                    {
                        Id = dto.Id,
                        Name = dto.Name,
                        Description = dto.Description,
                        IsSystem = dto.IsSystem,
                        IsDefault = dto.IsDefault
                    }).ToList();

                    return View(model);
                }
                else
                {
                    TempData["ErrorMessage"] = response.Message;
                    return View(new System.Collections.Generic.List<TemplateViewModel>());
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading templates: {ex.Message}";
                return View(new System.Collections.Generic.List<TemplateViewModel>());
            }
        }

        public IActionResult Create()
        {
            var model = new TemplateViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TemplateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Map ViewModel to DTO
                var dto = new WorkLogs.Core.DTOs.CreateTemplateDto
                {
                    Name = model.Name,
                    Description = model.Description,
                    IsDefault = model.IsDefault,
                    Sections = new System.Collections.Generic.List<WorkLogs.Core.DTOs.CreateTemplateSectionDto>()
                };

                // Call API
                var response = await _apiClient.PostAsync<WorkLogs.Core.DTOs.ApiResponse<object>>(
                    "templates?userId=1", 
                    dto);

                if (response.Success)
                {
                    TempData["SuccessMessage"] = "Template created successfully";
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
                TempData["ErrorMessage"] = $"Error creating template: {ex.Message}";
                return View(model);
            }
        }
    }
}
