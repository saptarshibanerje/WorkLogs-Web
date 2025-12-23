using System;
using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class ReportViewModel
    {
        [Required]
        [Display(Name = "Report Type")]
        public string ReportType { get; set; } // Daily, Weekly, Monthly, Custom, User, Project
        
        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        
        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        
        [Display(Name = "User")]
        public int? UserId { get; set; }
        
        public string UserName { get; set; }
        
        [Display(Name = "Project Tag")]
        public string ProjectTag { get; set; }
        
        public object Data { get; set; }
        
        [Display(Name = "Generated At")]
        public DateTime GeneratedAt { get; set; }
        
        // Report-specific properties
        public ReportSummary Summary { get; set; } = new ReportSummary();
        
        // Export options
        [Display(Name = "Export Format")]
        public string ExportFormat { get; set; } // PDF, Excel, CSV
    }

    public class ReportSummary
    {
        public int TotalWorkLogs { get; set; }
        public int TotalItems { get; set; }
        public double TotalHours { get; set; }
        public int UniqueProjects { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public double AverageHoursPerDay { get; set; }
        public string MostActiveDay { get; set; }
        public string MostWorkedProject { get; set; }
    }
}
