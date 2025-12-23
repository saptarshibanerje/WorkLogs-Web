using System;
using System.Collections.Generic;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Main work log entry for a specific date
    /// </summary>
    public class WorkLogEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime LogDate { get; set; }
        public string Title { get; set; } // Optional title for the day
        
        // Navigation properties
        public User User { get; set; }
        public ICollection<WorkLogSection> Sections { get; set; }
        
        // Metadata
        public bool IsSent { get; set; } = false;
        public DateTime? SentAt { get; set; }
        public string SentTo { get; set; } // Email recipients (comma-separated)
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // For linking across days
        public int? LinkedFromEntryId { get; set; }
        public WorkLogEntry LinkedFromEntry { get; set; }
        public ICollection<WorkLogEntry> LinkedToEntries { get; set; }
    }
}
