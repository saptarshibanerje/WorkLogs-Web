using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkLogs.Core.DTOs;
using WorkLogs.Core.Entities;
using WorkLogs.Core.Interfaces;

namespace WorkLogs.API.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class TemplatesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public TemplatesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get all templates
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<TemplateListDto>>>> GetAll([FromQuery] int userId = 0, [FromQuery] bool includeSystem = true)
        {
            try
            {
                var query = await _unitOfWork.WorkLogTemplates
                    .FindAsync(t => true);

                var templates = query.AsEnumerable();

                if (userId > 0)
                {
                    templates = templates.Where(t => 
                        (includeSystem && t.IsSystem) || 
                        t.UserId == userId);
                }
                else if (!includeSystem)
                {
                    templates = templates.Where(t => !t.IsSystem);
                }

                var dtos = new List<TemplateListDto>();
                foreach (var t in templates
                    .OrderByDescending(t => t.IsDefault)
                    .ThenByDescending(t => t.IsSystem)
                    .ThenBy(t => t.Name))
                {
                    // Load sections count for this template
                    var sections = await _unitOfWork.TemplateSections
                        .FindAsync(s => s.TemplateId == t.Id);
                    
                    dtos.Add(new TemplateListDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Description = t.Description,
                        IsSystem = t.IsSystem,
                        IsDefault = t.IsDefault,
                        SectionCount = sections.Count()
                    });
                }

                return Ok(ApiResponse<List<TemplateListDto>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<TemplateListDto>>.ErrorResponse($"Error retrieving templates: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get a specific template by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<TemplateDto>>> GetById(int id)
        {
            try
            {
                var templates = await _unitOfWork.WorkLogTemplates
                    .FindAsync(t => t.Id == id);

                var template = templates.FirstOrDefault();
                if (template == null)
                    return NotFound(ApiResponse<TemplateDto>.ErrorResponse("Template not found"));

                // Load sections separately
                var sections = await _unitOfWork.TemplateSections
                    .FindAsync(s => s.TemplateId == id);

                var dto = new TemplateDto
                {
                    Id = template.Id,
                    Name = template.Name,
                    Description = template.Description,
                    UserId = template.UserId,
                    IsSystem = template.IsSystem,
                    IsDefault = template.IsDefault,
                    CreatedAt = template.CreatedAt,
                    UpdatedAt = template.UpdatedAt,
                    Sections = sections.OrderBy(s => s.DisplayOrder).Select(s => new TemplateSectionDto
                    {
                        Id = s.Id,
                        TemplateId = s.TemplateId,
                        SectionName = s.SectionName,
                        DisplayOrder = s.DisplayOrder,
                        Icon = s.Icon,
                        CreatedAt = s.CreatedAt
                    }).ToList()
                };

                return Ok(ApiResponse<TemplateDto>.SuccessResponse(dto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<TemplateDto>.ErrorResponse($"Error retrieving template: {ex.Message}"));
            }
        }

        /// <summary>
        /// Create a new template
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<object>>> Create([FromBody] CreateTemplateDto dto, [FromQuery] int userId = 1)
        {
            try
            {
                var template = new WorkLogTemplate
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    UserId = userId,
                    IsSystem = false,
                    IsDefault = dto.IsDefault,
                    CreatedAt = DateTime.UtcNow,
                    Sections = new List<TemplatSection>()
                };

                foreach (var sectionDto in dto.Sections)
                {
                    template.Sections.Add(new TemplatSection
                    {
                        SectionName = sectionDto.SectionName,
                        DisplayOrder = sectionDto.DisplayOrder,
                        Icon = sectionDto.Icon,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                // If this is the default template, unset other defaults for this user
                if (dto.IsDefault)
                {
                    var existingDefaults = await _unitOfWork.WorkLogTemplates
                        .FindAsync(t => t.UserId == userId && t.IsDefault && !t.IsSystem);
                    
                    foreach (var existing in existingDefaults)
                    {
                        existing.IsDefault = false;
                        existing.UpdatedAt = DateTime.UtcNow;
                        await _unitOfWork.WorkLogTemplates.UpdateAsync(existing);
                    }
                }

                await _unitOfWork.WorkLogTemplates.AddAsync(template);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = template.Id },
                    ApiResponse<object>.SuccessResponse(new { id = template.Id }, "Template created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error creating template: {ex.Message}"));
            }
        }

        /// <summary>
        /// Update a template
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Update(int id, [FromBody] UpdateTemplateDto dto, [FromQuery] int userId = 1)
        {
            try
            {
                var templates = await _unitOfWork.WorkLogTemplates
                    .FindAsync(t => t.Id == id);

                var template = templates.FirstOrDefault();
                if (template == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Template not found"));

                if (template.IsSystem)
                    return BadRequest(ApiResponse<object>.ErrorResponse("Cannot modify system templates"));

                if (template.UserId != userId)
                    return Forbid();

                if (!string.IsNullOrWhiteSpace(dto.Name))
                    template.Name = dto.Name;

                if (dto.Description != null)
                    template.Description = dto.Description;

                if (dto.IsDefault.HasValue)
                {
                    if (dto.IsDefault.Value && !template.IsDefault)
                    {
                        // Unset other defaults
                        var existingDefaults = await _unitOfWork.WorkLogTemplates
                            .FindAsync(t => t.UserId == userId && t.IsDefault && t.Id != id && !t.IsSystem);
                        
                        foreach (var existing in existingDefaults)
                        {
                            existing.IsDefault = false;
                            existing.UpdatedAt = DateTime.UtcNow;
                            await _unitOfWork.WorkLogTemplates.UpdateAsync(existing);
                        }
                    }
                    template.IsDefault = dto.IsDefault.Value;
                }

                template.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.WorkLogTemplates.UpdateAsync(template);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "Template updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error updating template: {ex.Message}"));
            }
        }

        /// <summary>
        /// Delete a template
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id, [FromQuery] int userId = 1)
        {
            try
            {
                var template = await _unitOfWork.WorkLogTemplates.GetByIdAsync(id);
                if (template == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Template not found"));

                if (template.IsSystem)
                    return BadRequest(ApiResponse<object>.ErrorResponse("Cannot delete system templates"));

                if (template.UserId != userId)
                    return Forbid();

                await _unitOfWork.WorkLogTemplates.DeleteAsync(template);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "Template deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error deleting template: {ex.Message}"));
            }
        }

        /// <summary>
        /// Clone a template (create a copy)
        /// </summary>
        [HttpPost("{id}/clone")]
        public async Task<ActionResult<ApiResponse<object>>> Clone(int id, [FromQuery] int userId = 1, [FromQuery] string name = null)
        {
            try
            {
                var templates = await _unitOfWork.WorkLogTemplates
                    .FindAsync(t => t.Id == id);

                var source = templates.FirstOrDefault();
                if (source == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Template not found"));

                // Load sections separately
                var sourceSections = await _unitOfWork.TemplateSections
                    .FindAsync(s => s.TemplateId == id);

                var clone = new WorkLogTemplate
                {
                    Name = name ?? $"{source.Name} (Copy)",
                    Description = source.Description,
                    UserId = userId,
                    IsSystem = false,
                    IsDefault = false,
                    CreatedAt = DateTime.UtcNow,
                    Sections = new List<TemplatSection>()
                };

                foreach (var section in sourceSections.OrderBy(s => s.DisplayOrder))
                {
                    clone.Sections.Add(new TemplatSection
                    {
                        SectionName = section.SectionName,
                        DisplayOrder = section.DisplayOrder,
                        Icon = section.Icon,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await _unitOfWork.WorkLogTemplates.AddAsync(clone);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = clone.Id },
                    ApiResponse<object>.SuccessResponse(new { id = clone.Id }, "Template cloned successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error cloning template: {ex.Message}"));
            }
        }
    }
}
