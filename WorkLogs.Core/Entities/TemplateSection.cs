using System;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Section definition within a template
    /// </summary>
    public class TemplatSection
    {
        public int Id { get; set; }
        public int TemplateId { get; set; }
        public string SectionName { get; set; } // e.g., "✅ Completed", "🔃 In Progress"
        public int DisplayOrder { get; set; }
        public string Icon { get; set; } // Emoji or icon class
        
        // Navigation properties
        public WorkLogTemplate Template { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
