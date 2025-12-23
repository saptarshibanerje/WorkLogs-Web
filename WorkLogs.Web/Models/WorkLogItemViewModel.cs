using System;
using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class WorkLogItemViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(2000, MinimumLength = 1)]
        [Display(Name = "Content")]
        public string Content { get; set; }
        
        [Display(Name = "Content (HTML)")]
        public string ContentHtml { get; set; }
        
        [Required]
        [Range(0, 999)]
        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }
        
        [StringLength(50)]
        [Display(Name = "Project Tag")]
        public string ProjectTag { get; set; }
        
        [Range(0, 24)]
        [Display(Name = "Hours Spent")]
        public double HoursSpent { get; set; }
        
        [StringLength(20)]
        [Display(Name = "Priority")]
        public string Priority { get; set; } // Low, Medium, High, Critical
        
        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; }
        
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }
        
        // Helper properties
        public string PriorityBadgeClass => Priority?.ToLower() switch
        {
            "critical" => "badge-danger",
            "high" => "badge-warning",
            "medium" => "badge-info",
            "low" => "badge-secondary",
            _ => "badge-light"
        };
    }
}
