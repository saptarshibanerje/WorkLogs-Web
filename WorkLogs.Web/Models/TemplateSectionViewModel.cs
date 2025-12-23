using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class TemplateSectionViewModel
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
    }
}
