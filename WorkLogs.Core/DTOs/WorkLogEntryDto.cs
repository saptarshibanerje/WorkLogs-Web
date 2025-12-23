using System;
using System.Collections.Generic;

namespace WorkLogs.Core.DTOs
{
    public class WorkLogEntryDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string UserEmail { get; set; }
        public DateTime LogDate { get; set; }
        public string Title { get; set; }
        public bool IsSent { get; set; }
        public DateTime? SentAt { get; set; }
        public string SentTo { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? LinkedFromEntryId { get; set; }
        public List<WorkLogSectionDto> Sections { get; set; } = new List<WorkLogSectionDto>();
    }

    public class CreateWorkLogEntryDto
    {
        public DateTime LogDate { get; set; }
        public string Title { get; set; }
        public int? TemplateId { get; set; }
        public List<CreateWorkLogSectionDto> Sections { get; set; } = new List<CreateWorkLogSectionDto>();
    }

    public class UpdateWorkLogEntryDto
    {
        public string Title { get; set; }
        public bool? IsSent { get; set; }
    }

    public class WorkLogEntryListDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public DateTime LogDate { get; set; }
        public string Title { get; set; }
        public bool IsSent { get; set; }
        public DateTime? SentAt { get; set; }
        public int SectionCount { get; set; }
        public int ItemCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
