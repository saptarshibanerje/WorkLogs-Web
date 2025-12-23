using System;
using System.Collections.Generic;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Individual work item within a section
    /// </summary>
    public class WorkLogItem
    {
        public int Id { get; set; }
        public int WorkLogSectionId { get; set; }
        public string Content { get; set; } // The actual work item text
        public string ContentHtml { get; set; } // HTML version if using rich text editor
        public int DisplayOrder { get; set; }
        
        // Optional fields (configurable)
        public string ProjectTag { get; set; } // e.g., "RBAC", "HRMS"
        public decimal? HoursSpent { get; set; } // Time tracking
        public string Priority { get; set; } // High, Medium, Low
        
        // Navigation properties
        public WorkLogSection WorkLogSection { get; set; }
        
        // For continuation across days
        public int? LinkedFromItemId { get; set; }
        public WorkLogItem LinkedFromItem { get; set; }
        public ICollection<WorkLogItem> LinkedToItems { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
