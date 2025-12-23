using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class ConfigurationViewModel
    {
        public EmailSettingsViewModel EmailSettings { get; set; } = new EmailSettingsViewModel();
        
        public UserSettingsViewModel UserSettings { get; set; } = new UserSettingsViewModel();
        
        public SystemSettingsViewModel SystemSettings { get; set; } = new SystemSettingsViewModel();
    }

    public class EmailSettingsViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "SMTP Server")]
        public string SmtpServer { get; set; }
        
        [Required]
        [Range(1, 65535)]
        [Display(Name = "SMTP Port")]
        public int SmtpPort { get; set; }
        
        [Required]
        [EmailAddress]
        [Display(Name = "From Email")]
        public string FromEmail { get; set; }
        
        [Required]
        [StringLength(100)]
        [Display(Name = "From Name")]
        public string FromName { get; set; }
        
        [StringLength(100)]
        [Display(Name = "Username")]
        public string Username { get; set; }
        
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
        
        [Display(Name = "Enable SSL")]
        public bool EnableSsl { get; set; }
        
        [Display(Name = "Enable Email Notifications")]
        public bool EnableNotifications { get; set; }
    }

    public class UserSettingsViewModel
    {
        [Display(Name = "Default Template")]
        public int? DefaultTemplateId { get; set; }
        
        [Display(Name = "Auto-save Enabled")]
        public bool AutoSaveEnabled { get; set; }
        
        [Range(1, 60)]
        [Display(Name = "Auto-save Interval (minutes)")]
        public int AutoSaveInterval { get; set; } = 5;
        
        [Display(Name = "Email Notifications")]
        public bool EmailNotifications { get; set; }
        
        [Display(Name = "Daily Reminder Time")]
        [DataType(DataType.Time)]
        public string DailyReminderTime { get; set; }
        
        [Display(Name = "Theme")]
        public string Theme { get; set; } // Light, Dark, Auto
        
        [Display(Name = "Date Format")]
        public string DateFormat { get; set; } = "MM/dd/yyyy";
        
        [Display(Name = "Time Format")]
        public string TimeFormat { get; set; } = "hh:mm tt";
    }

    public class SystemSettingsViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Application Name")]
        public string ApplicationName { get; set; } = "WorkLogs";
        
        [Display(Name = "Allow User Registration")]
        public bool AllowUserRegistration { get; set; }
        
        [Display(Name = "Require Email Verification")]
        public bool RequireEmailVerification { get; set; }
        
        [Range(1, 365)]
        [Display(Name = "Session Timeout (minutes)")]
        public int SessionTimeout { get; set; } = 60;
        
        [Range(1, 1000)]
        [Display(Name = "Max Items Per Log")]
        public int MaxItemsPerLog { get; set; } = 50;
        
        [Display(Name = "Enable Audit Logging")]
        public bool EnableAuditLogging { get; set; }
        
        [Display(Name = "Maintenance Mode")]
        public bool MaintenanceMode { get; set; }
        
        [StringLength(500)]
        [Display(Name = "Maintenance Message")]
        public string MaintenanceMessage { get; set; }
    }
}
