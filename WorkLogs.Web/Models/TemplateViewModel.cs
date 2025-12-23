using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class TemplateViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100, MinimumLength = 3)]
        [Display(Name = "Template Name")]
        public string Name { get; set; }
        
        [StringLength(500)]
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Display(Name = "System Template")]
        public bool IsSystem { get; set; }
        
        [Display(Name = "Default Template")]
        public bool IsDefault { get; set; }
        
        [Display(Name = "User ID")]
        public int? UserId { get; set; }
        
        public List<TemplateSectionViewModel> Sections { get; set; } = new List<TemplateSectionViewModel>();
        
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }
        
        // Additional computed properties
        public int SectionCount => Sections?.Count ?? 0;
        
        public string TemplateType => IsSystem ? "System" : "Custom";
    }
}
