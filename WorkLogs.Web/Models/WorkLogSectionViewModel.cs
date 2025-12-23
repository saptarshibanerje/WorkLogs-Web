using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace WorkLogs.Web.Models
{
    public class WorkLogSectionViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Section Name")]
        public string SectionName { get; set; }
        
        [Required]
        [Range(0, 999)]
        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }
        
        public List<WorkLogItemViewModel> Items { get; set; } = new List<WorkLogItemViewModel>();
        
        // Additional computed properties
        public int ItemCount => Items?.Count ?? 0;
        
        public double SectionHours => Items?.Sum(i => i.HoursSpent) ?? 0;
    }
}
