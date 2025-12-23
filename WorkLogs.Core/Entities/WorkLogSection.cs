using System;
using System.Collections.Generic;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Section within a work log (e.g., Completed, In Progress, Learnings, Blockers)
    /// </summary>
    public class WorkLogSection
    {
        public int Id { get; set; }
        public int WorkLogEntryId { get; set; }
        public string SectionName { get; set; } // e.g., "Completed", "In Progress"
        public int DisplayOrder { get; set; } // Order in which sections appear
        
        // Navigation properties
        public WorkLogEntry WorkLogEntry { get; set; }
        public ICollection<WorkLogItem> Items { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
