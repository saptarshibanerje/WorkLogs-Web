using System;
using System.Collections.Generic;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// User entity representing system users
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } // For future authentication
        public string Name { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string MobileNumber { get; set; }
        public string IntercomNumber { get; set; }
        public int? ManagerId { get; set; }
        
        // Navigation properties
        public User Manager { get; set; }
        public ICollection<User> Subordinates { get; set; }
        public ICollection<WorkLogEntry> WorkLogEntries { get; set; }
        public ICollection<WorkLogTemplate> Templates { get; set; }
        public ICollection<UserSettings> UserSettings { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}
