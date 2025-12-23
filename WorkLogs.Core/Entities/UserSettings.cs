using System;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// User-specific settings and preferences
    /// </summary>
    public class UserSettings
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string SettingKey { get; set; } // e.g., "DefaultEmailRecipient", "PreferredEditor"
        public string SettingValue { get; set; }
        public string SettingType { get; set; } // "String", "Boolean", "Integer", "Json"
        
        // Navigation properties
        public User User { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
