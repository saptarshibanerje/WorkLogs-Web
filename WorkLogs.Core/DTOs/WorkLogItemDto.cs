using System;

namespace WorkLogs.Core.DTOs
{
    public class WorkLogItemDto
    {
        public int Id { get; set; }
        public int WorkLogSectionId { get; set; }
        public string Content { get; set; }
        public string ContentHtml { get; set; }
        public int DisplayOrder { get; set; }
        public string ProjectTag { get; set; }
        public decimal? HoursSpent { get; set; }
        public string Priority { get; set; }
        public int? LinkedFromItemId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateWorkLogItemDto
    {
        public string Content { get; set; }
        public string ContentHtml { get; set; }
        public int DisplayOrder { get; set; }
        public string ProjectTag { get; set; }
        public decimal? HoursSpent { get; set; }
        public string Priority { get; set; }
        public int? LinkedFromItemId { get; set; }
    }

    public class UpdateWorkLogItemDto
    {
        public string Content { get; set; }
        public string ContentHtml { get; set; }
        public int? DisplayOrder { get; set; }
        public string ProjectTag { get; set; }
        public decimal? HoursSpent { get; set; }
        public string Priority { get; set; }
    }
}
