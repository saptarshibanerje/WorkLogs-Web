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
    public class WorkLogsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public WorkLogsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get all work log entries with pagination
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResponse<WorkLogEntryListDto>>> GetAll(
            [FromQuery] int userId = 0,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] bool? isSent = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = await _unitOfWork.WorkLogEntries
                    .FindAsync(e => true);

                // Apply filters
                if (userId > 0)
                    query = query.Where(e => e.UserId == userId);

                if (startDate.HasValue)
                    query = query.Where(e => e.LogDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(e => e.LogDate <= endDate.Value);

                if (isSent.HasValue)
                    query = query.Where(e => e.IsSent == isSent.Value);

                var totalCount = query.Count();
                
                var pagedEntries = query
                    .OrderByDescending(e => e.LogDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var entries = new List<WorkLogEntryListDto>();
                foreach (var e in pagedEntries)
                {
                    var user = await _unitOfWork.Users.GetByIdAsync(e.UserId);
                    var sections = await _unitOfWork.WorkLogSections.FindAsync(s => s.WorkLogEntryId == e.Id);
                    var sectionsList = sections.ToList();
                    
                    var itemCount = 0;
                    foreach (var section in sectionsList)
                    {
                        var items = await _unitOfWork.WorkLogItems.FindAsync(i => i.WorkLogSectionId == section.Id);
                        itemCount += items.Count();
                    }

                    entries.Add(new WorkLogEntryListDto
                    {
                        Id = e.Id,
                        UserId = e.UserId,
                        Username = user?.Username,
                        LogDate = e.LogDate,
                        Title = e.Title,
                        IsSent = e.IsSent,
                        SentAt = e.SentAt,
                        SectionCount = sectionsList.Count,
                        ItemCount = itemCount,
                        CreatedAt = e.CreatedAt
                    });
                }

                return Ok(PagedResponse<WorkLogEntryListDto>.Create(entries, totalCount, pageNumber, pageSize));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error retrieving work logs: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get a specific work log entry by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<WorkLogEntryDto>>> GetById(int id)
        {
            try
            {
                var entries = await _unitOfWork.WorkLogEntries
                    .FindAsync(e => e.Id == id);

                var entry = entries.FirstOrDefault();

                if (entry == null)
                    return NotFound(ApiResponse<WorkLogEntryDto>.ErrorResponse("Work log entry not found"));

                // Load related data separately
                var user = await _unitOfWork.Users.GetByIdAsync(entry.UserId);
                var sections = await _unitOfWork.WorkLogSections.FindAsync(s => s.WorkLogEntryId == id);
                var sectionsList = sections.OrderBy(s => s.DisplayOrder).ToList();

                var sectionDtos = new List<WorkLogSectionDto>();
                foreach (var s in sectionsList)
                {
                    var items = await _unitOfWork.WorkLogItems.FindAsync(i => i.WorkLogSectionId == s.Id);
                    var itemDtos = items.OrderBy(i => i.DisplayOrder).Select(i => new WorkLogItemDto
                    {
                        Id = i.Id,
                        WorkLogSectionId = i.WorkLogSectionId,
                        Content = i.Content,
                        ContentHtml = i.ContentHtml,
                        DisplayOrder = i.DisplayOrder,
                        ProjectTag = i.ProjectTag,
                        HoursSpent = i.HoursSpent,
                        Priority = i.Priority,
                        LinkedFromItemId = i.LinkedFromItemId,
                        CreatedAt = i.CreatedAt,
                        UpdatedAt = i.UpdatedAt
                    }).ToList();

                    sectionDtos.Add(new WorkLogSectionDto
                    {
                        Id = s.Id,
                        WorkLogEntryId = s.WorkLogEntryId,
                        SectionName = s.SectionName,
                        DisplayOrder = s.DisplayOrder,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Items = itemDtos
                    });
                }

                var dto = new WorkLogEntryDto
                {
                    Id = entry.Id,
                    UserId = entry.UserId,
                    Username = user?.Username,
                    UserEmail = user?.Email,
                    LogDate = entry.LogDate,
                    Title = entry.Title,
                    IsSent = entry.IsSent,
                    SentAt = entry.SentAt,
                    SentTo = entry.SentTo,
                    CreatedAt = entry.CreatedAt,
                    UpdatedAt = entry.UpdatedAt,
                    LinkedFromEntryId = entry.LinkedFromEntryId,
                    Sections = sectionDtos
                };

                return Ok(ApiResponse<WorkLogEntryDto>.SuccessResponse(dto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<WorkLogEntryDto>.ErrorResponse($"Error retrieving work log: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get work log entry for a specific date (create if doesn't exist)
        /// </summary>
        [HttpGet("date/{date}")]
        public async Task<ActionResult<ApiResponse<WorkLogEntryDto>>> GetByDate(DateTime date, [FromQuery] int userId = 1)
        {
            try
            {
                var entries = await _unitOfWork.WorkLogEntries
                    .FindAsync(e => e.UserId == userId && e.LogDate.Date == date.Date);

                var entry = entries.FirstOrDefault();

                if (entry == null)
                {
                    // Get default template
                    var templates = await _unitOfWork.WorkLogTemplates
                        .FindAsync(t => t.IsDefault && (t.UserId == userId || t.IsSystem));

                    var template = templates.FirstOrDefault();
                    
                    // Load template sections if template exists
                    List<TemplatSection> templateSections = null;
                    if (template != null)
                    {
                        var sectionsQuery = await _unitOfWork.TemplateSections
                            .FindAsync(s => s.TemplateId == template.Id);
                        templateSections = sectionsQuery.OrderBy(s => s.DisplayOrder).ToList();
                    }

                    // Create new entry
                    entry = new WorkLogEntry
                    {
                        UserId = userId,
                        LogDate = date.Date,
                        Title = $"Work Log - {date:yyyy-MM-dd}",
                        IsSent = false,
                        CreatedAt = DateTime.UtcNow,
                        Sections = new List<WorkLogSection>()
                    };

                    if (templateSections != null && templateSections.Any())
                    {
                        foreach (var templateSection in templateSections)
                        {
                            entry.Sections.Add(new WorkLogSection
                            {
                                SectionName = templateSection.SectionName,
                                DisplayOrder = templateSection.DisplayOrder,
                                CreatedAt = DateTime.UtcNow,
                                Items = new List<WorkLogItem>()
                            });
                        }
                    }

                    await _unitOfWork.WorkLogEntries.AddAsync(entry);
                    await _unitOfWork.SaveChangesAsync();

                    // Reload with related data
                    var user = await _unitOfWork.Users.GetByIdAsync(entry.UserId);
                    var sections = await _unitOfWork.WorkLogSections.FindAsync(s => s.WorkLogEntryId == entry.Id);
                    var sectionsList = sections.OrderBy(s => s.DisplayOrder).ToList();

                    var sectionDtos = new List<WorkLogSectionDto>();
                    foreach (var s in sectionsList)
                    {
                        var items = await _unitOfWork.WorkLogItems.FindAsync(i => i.WorkLogSectionId == s.Id);
                        var itemDtos = items.OrderBy(i => i.DisplayOrder).Select(i => new WorkLogItemDto
                        {
                            Id = i.Id,
                            WorkLogSectionId = i.WorkLogSectionId,
                            Content = i.Content,
                            ContentHtml = i.ContentHtml,
                            DisplayOrder = i.DisplayOrder,
                            ProjectTag = i.ProjectTag,
                            HoursSpent = i.HoursSpent,
                            Priority = i.Priority,
                            LinkedFromItemId = i.LinkedFromItemId,
                            CreatedAt = i.CreatedAt,
                            UpdatedAt = i.UpdatedAt
                        }).ToList();

                        sectionDtos.Add(new WorkLogSectionDto
                        {
                            Id = s.Id,
                            WorkLogEntryId = s.WorkLogEntryId,
                            SectionName = s.SectionName,
                            DisplayOrder = s.DisplayOrder,
                            CreatedAt = s.CreatedAt,
                            UpdatedAt = s.UpdatedAt,
                            Items = itemDtos
                        });
                    }

                    var dto = new WorkLogEntryDto
                    {
                        Id = entry.Id,
                        UserId = entry.UserId,
                        Username = user?.Username,
                        UserEmail = user?.Email,
                        LogDate = entry.LogDate,
                        Title = entry.Title,
                        IsSent = entry.IsSent,
                        SentAt = entry.SentAt,
                        SentTo = entry.SentTo,
                        CreatedAt = entry.CreatedAt,
                        UpdatedAt = entry.UpdatedAt,
                        LinkedFromEntryId = entry.LinkedFromEntryId,
                        Sections = sectionDtos
                    };

                    return Ok(ApiResponse<WorkLogEntryDto>.SuccessResponse(dto));
                }

                // Entry exists - load related data
                var existingUser = await _unitOfWork.Users.GetByIdAsync(entry.UserId);
                var existingSections = await _unitOfWork.WorkLogSections.FindAsync(s => s.WorkLogEntryId == entry.Id);
                var existingSectionsList = existingSections.OrderBy(s => s.DisplayOrder).ToList();

                var existingSectionDtos = new List<WorkLogSectionDto>();
                foreach (var s in existingSectionsList)
                {
                    var items = await _unitOfWork.WorkLogItems.FindAsync(i => i.WorkLogSectionId == s.Id);
                    var itemDtos = items.OrderBy(i => i.DisplayOrder).Select(i => new WorkLogItemDto
                    {
                        Id = i.Id,
                        WorkLogSectionId = i.WorkLogSectionId,
                        Content = i.Content,
                        ContentHtml = i.ContentHtml,
                        DisplayOrder = i.DisplayOrder,
                        ProjectTag = i.ProjectTag,
                        HoursSpent = i.HoursSpent,
                        Priority = i.Priority,
                        LinkedFromItemId = i.LinkedFromItemId,
                        CreatedAt = i.CreatedAt,
                        UpdatedAt = i.UpdatedAt
                    }).ToList();

                    existingSectionDtos.Add(new WorkLogSectionDto
                    {
                        Id = s.Id,
                        WorkLogEntryId = s.WorkLogEntryId,
                        SectionName = s.SectionName,
                        DisplayOrder = s.DisplayOrder,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Items = itemDtos
                    });
                }

                var existingDto = new WorkLogEntryDto
                {
                    Id = entry.Id,
                    UserId = entry.UserId,
                    Username = existingUser?.Username,
                    UserEmail = existingUser?.Email,
                    LogDate = entry.LogDate,
                    Title = entry.Title,
                    IsSent = entry.IsSent,
                    SentAt = entry.SentAt,
                    SentTo = entry.SentTo,
                    CreatedAt = entry.CreatedAt,
                    UpdatedAt = entry.UpdatedAt,
                    LinkedFromEntryId = entry.LinkedFromEntryId,
                    Sections = existingSectionDtos
                };

                return Ok(ApiResponse<WorkLogEntryDto>.SuccessResponse(existingDto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<WorkLogEntryDto>.ErrorResponse($"Error retrieving/creating work log: {ex.Message}"));
            }
        }

        /// <summary>
        /// Create a new work log entry
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<WorkLogEntryDto>>> Create([FromBody] CreateWorkLogEntryDto dto, [FromQuery] int userId = 1)
        {
            try
            {
                // Check if entry already exists for this date
                var existing = await _unitOfWork.WorkLogEntries
                    .FindAsync(e => e.UserId == userId && e.LogDate.Date == dto.LogDate.Date);

                if (existing.Any())
                    return Conflict(ApiResponse<WorkLogEntryDto>.ErrorResponse("Work log entry already exists for this date"));

                var entry = new WorkLogEntry
                {
                    UserId = userId,
                    LogDate = dto.LogDate.Date,
                    Title = dto.Title ?? $"Work Log - {dto.LogDate:yyyy-MM-dd}",
                    IsSent = false,
                    CreatedAt = DateTime.UtcNow,
                    Sections = new List<WorkLogSection>()
                };

                // If template specified, load sections from template
                if (dto.TemplateId.HasValue)
                {
                    var templates = await _unitOfWork.WorkLogTemplates
                        .FindAsync(t => t.Id == dto.TemplateId.Value);

                    var template = templates.FirstOrDefault();
                    if (template != null)
                    {
                        var templateSections = await _unitOfWork.TemplateSections
                            .FindAsync(s => s.TemplateId == template.Id);
                        
                        foreach (var templateSection in templateSections.OrderBy(s => s.DisplayOrder))
                        {
                            entry.Sections.Add(new WorkLogSection
                            {
                                SectionName = templateSection.SectionName,
                                DisplayOrder = templateSection.DisplayOrder,
                                CreatedAt = DateTime.UtcNow,
                                Items = new List<WorkLogItem>()
                            });
                        }
                    }
                }
                else if (dto.Sections.Any())
                {
                    // Use provided sections
                    foreach (var sectionDto in dto.Sections)
                    {
                        var section = new WorkLogSection
                        {
                            SectionName = sectionDto.SectionName,
                            DisplayOrder = sectionDto.DisplayOrder,
                            CreatedAt = DateTime.UtcNow,
                            Items = new List<WorkLogItem>()
                        };

                        foreach (var itemDto in sectionDto.Items)
                        {
                            section.Items.Add(new WorkLogItem
                            {
                                Content = itemDto.Content,
                                ContentHtml = itemDto.ContentHtml,
                                DisplayOrder = itemDto.DisplayOrder,
                                ProjectTag = itemDto.ProjectTag,
                                HoursSpent = itemDto.HoursSpent,
                                Priority = itemDto.Priority,
                                LinkedFromItemId = itemDto.LinkedFromItemId,
                                CreatedAt = DateTime.UtcNow
                            });
                        }

                        entry.Sections.Add(section);
                    }
                }

                await _unitOfWork.WorkLogEntries.AddAsync(entry);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = entry.Id }, 
                    ApiResponse<object>.SuccessResponse(new { id = entry.Id }, "Work log entry created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<WorkLogEntryDto>.ErrorResponse($"Error creating work log: {ex.Message}"));
            }
        }

        /// <summary>
        /// Update a work log entry
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Update(int id, [FromBody] UpdateWorkLogEntryDto dto)
        {
            try
            {
                var entries = await _unitOfWork.WorkLogEntries
                    .FindAsync(e => e.Id == id);

                var entry = entries.FirstOrDefault();
                if (entry == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Work log entry not found"));

                if (!string.IsNullOrWhiteSpace(dto.Title))
                    entry.Title = dto.Title;

                if (dto.IsSent.HasValue)
                {
                    entry.IsSent = dto.IsSent.Value;
                    if (dto.IsSent.Value && !entry.SentAt.HasValue)
                        entry.SentAt = DateTime.UtcNow;
                }

                entry.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.WorkLogEntries.UpdateAsync(entry);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "Work log entry updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error updating work log: {ex.Message}"));
            }
        }

        /// <summary>
        /// Delete a work log entry
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            try
            {
                var entry = await _unitOfWork.WorkLogEntries.GetByIdAsync(id);
                if (entry == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Work log entry not found"));

                await _unitOfWork.WorkLogEntries.DeleteAsync(entry);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "Work log entry deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error deleting work log: {ex.Message}"));
            }
        }

        /// <summary>
        /// Add a section to a work log entry
        /// </summary>
        [HttpPost("{entryId}/sections")]
        public async Task<ActionResult<ApiResponse<object>>> AddSection(int entryId, [FromBody] CreateWorkLogSectionDto dto)
        {
            try
            {
                var entries = await _unitOfWork.WorkLogEntries
                    .FindAsync(e => e.Id == entryId);

                var entry = entries.FirstOrDefault();
                if (entry == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Work log entry not found"));

                var section = new WorkLogSection
                {
                    WorkLogEntryId = entryId,
                    SectionName = dto.SectionName,
                    DisplayOrder = dto.DisplayOrder,
                    CreatedAt = DateTime.UtcNow,
                    Items = new List<WorkLogItem>()
                };

                foreach (var itemDto in dto.Items)
                {
                    section.Items.Add(new WorkLogItem
                    {
                        Content = itemDto.Content,
                        ContentHtml = itemDto.ContentHtml,
                        DisplayOrder = itemDto.DisplayOrder,
                        ProjectTag = itemDto.ProjectTag,
                        HoursSpent = itemDto.HoursSpent,
                        Priority = itemDto.Priority,
                        LinkedFromItemId = itemDto.LinkedFromItemId,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await _unitOfWork.WorkLogSections.AddAsync(section);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(new { id = section.Id }, "Section added successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error adding section: {ex.Message}"));
            }
        }

        /// <summary>
        /// Add an item to a section
        /// </summary>
        [HttpPost("{entryId}/sections/{sectionId}/items")]
        public async Task<ActionResult<ApiResponse<object>>> AddItem(int entryId, int sectionId, [FromBody] CreateWorkLogItemDto dto)
        {
            try
            {
                var sections = await _unitOfWork.WorkLogSections
                    .FindAsync(s => s.Id == sectionId && s.WorkLogEntryId == entryId);

                var section = sections.FirstOrDefault();
                if (section == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Section not found"));

                var item = new WorkLogItem
                {
                    WorkLogSectionId = sectionId,
                    Content = dto.Content,
                    ContentHtml = dto.ContentHtml,
                    DisplayOrder = dto.DisplayOrder,
                    ProjectTag = dto.ProjectTag,
                    HoursSpent = dto.HoursSpent,
                    Priority = dto.Priority,
                    LinkedFromItemId = dto.LinkedFromItemId,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.WorkLogItems.AddAsync(item);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(new { id = item.Id }, "Item added successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error adding item: {ex.Message}"));
            }
        }

        /// <summary>
        /// Update a work log item
        /// </summary>
        [HttpPut("{entryId}/sections/{sectionId}/items/{itemId}")]
        public async Task<ActionResult<ApiResponse<object>>> UpdateItem(int entryId, int sectionId, int itemId, [FromBody] UpdateWorkLogItemDto dto)
        {
            try
            {
                var items = await _unitOfWork.WorkLogItems
                    .FindAsync(i => i.Id == itemId && i.WorkLogSectionId == sectionId);

                var item = items.FirstOrDefault();
                if (item == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Item not found"));

                if (!string.IsNullOrWhiteSpace(dto.Content))
                    item.Content = dto.Content;

                if (!string.IsNullOrWhiteSpace(dto.ContentHtml))
                    item.ContentHtml = dto.ContentHtml;

                if (dto.DisplayOrder.HasValue)
                    item.DisplayOrder = dto.DisplayOrder.Value;

                if (dto.ProjectTag != null)
                    item.ProjectTag = dto.ProjectTag;

                if (dto.HoursSpent.HasValue)
                    item.HoursSpent = dto.HoursSpent;

                if (dto.Priority != null)
                    item.Priority = dto.Priority;

                item.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.WorkLogItems.UpdateAsync(item);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "Item updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error updating item: {ex.Message}"));
            }
        }

        /// <summary>
        /// Delete a work log item
        /// </summary>
        [HttpDelete("{entryId}/sections/{sectionId}/items/{itemId}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteItem(int entryId, int sectionId, int itemId)
        {
            try
            {
                var item = await _unitOfWork.WorkLogItems.GetByIdAsync(itemId);
                if (item == null || item.WorkLogSectionId != sectionId)
                    return NotFound(ApiResponse<object>.ErrorResponse("Item not found"));

                await _unitOfWork.WorkLogItems.DeleteAsync(item);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "Item deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error deleting item: {ex.Message}"));
            }
        }
    }
}
