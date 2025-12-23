using System;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Audit log for tracking changes (future scope)
    /// </summary>
    public class AuditLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string EntityName { get; set; } // WorkLogEntry, WorkLogItem, etc.
        public int EntityId { get; set; }
        public string Action { get; set; } // Create, Update, Delete, View
        public string OldValues { get; set; } // JSON
        public string NewValues { get; set; } // JSON
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        
        // Navigation properties
        public User User { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
