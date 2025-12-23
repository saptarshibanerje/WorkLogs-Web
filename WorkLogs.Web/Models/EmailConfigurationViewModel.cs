using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class EmailConfigurationViewModel
    {
        [Required]
        [Display(Name = "SMTP Host")]
        public string SmtpHost { get; set; }

        [Required]
        [Range(1, 65535)]
        [Display(Name = "SMTP Port")]
        public int SmtpPort { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "From Email")]
        public string FromEmail { get; set; }

        [Display(Name = "From Name")]
        public string FromName { get; set; }

        [Display(Name = "Username")]
        public string Username { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Enable SSL")]
        public bool EnableSsl { get; set; } = true;

        [Display(Name = "Enable Outlook Integration")]
        public bool EnableOutlookIntegration { get; set; } = false;

        [Display(Name = "Test Email Address")]
        [EmailAddress]
        public string TestEmailAddress { get; set; }
    }
}
