using System;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Email configuration (SMTP or Outlook COM)
    /// </summary>
    public class EmailConfiguration
    {
        public int Id { get; set; }
        public int? UserId { get; set; } // Null for global config, UserId for user-specific
        public string ConfigurationType { get; set; } // "SMTP" or "OutlookCOM"
        
        // SMTP settings
        public string SmtpServer { get; set; }
        public int? SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpPasswordEncrypted { get; set; } // Encrypted password
        public bool SmtpUseSsl { get; set; } = true;
        
        // Email settings
        public string DefaultRecipient { get; set; }
        public string DefaultCc { get; set; }
        public string DefaultBcc { get; set; }
        public string SubjectPrefix { get; set; }
        
        // Outlook COM settings
        public bool UseOutlookCom { get; set; } = false;
        
        // Navigation properties
        public User User { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
