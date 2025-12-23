using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace WorkLogs.Web.Models
{
    public class WorkLogViewModel
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        
        [Required]
        [Display(Name = "Log Date")]
        [DataType(DataType.Date)]
        public DateTime WorkLogDate { get; set; }
        
        [Required]
        [StringLength(200, MinimumLength = 3)]
        [Display(Name = "Title")]
        public string Title { get; set; }
        
        [Display(Name = "Sent")]
        public bool IsSent { get; set; }
        
        public List<WorkLogSectionViewModel> Sections { get; set; } = new List<WorkLogSectionViewModel>();
        
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }
        
        [Display(Name = "Updated At")]
        public DateTime? UpdatedAt { get; set; }
        
        // Additional computed properties
        public int TotalItems => Sections?.Sum(s => s.Items?.Count ?? 0) ?? 0;
        
        public double TotalHours => Sections?.SelectMany(s => s.Items ?? new List<WorkLogItemViewModel>())
                                            .Sum(i => i.HoursSpent) ?? 0;
    }
}
