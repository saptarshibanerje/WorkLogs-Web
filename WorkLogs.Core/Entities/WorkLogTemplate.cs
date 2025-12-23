using System;
using System.Collections.Generic;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Template for work log sections (predefined or custom)
    /// </summary>
    public class WorkLogTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; } // e.g., "Standard", "Developer", "Manager"
        public string Description { get; set; }
        public int? UserId { get; set; } // Null for system templates, UserId for custom templates
        public bool IsSystem { get; set; } = false; // System templates vs user templates
        public bool IsDefault { get; set; } = false; // Default template for user
        
        // Navigation properties
        public User User { get; set; }
        public ICollection<TemplatSection> Sections { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
