using System;
using System.Collections.Generic;

namespace WorkLogs.Core.DTOs
{
    public class WorkLogSectionDto
    {
        public int Id { get; set; }
        public int WorkLogEntryId { get; set; }
        public string SectionName { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<WorkLogItemDto> Items { get; set; } = new List<WorkLogItemDto>();
    }

    public class CreateWorkLogSectionDto
    {
        public string SectionName { get; set; }
        public int DisplayOrder { get; set; }
        public List<CreateWorkLogItemDto> Items { get; set; } = new List<CreateWorkLogItemDto>();
    }

    public class UpdateWorkLogSectionDto
    {
        public string SectionName { get; set; }
        public int? DisplayOrder { get; set; }
    }
}
