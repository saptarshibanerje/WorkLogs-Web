using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class SearchViewModel
    {
        [Display(Name = "Search Query")]
        [StringLength(200)]
        public string Query { get; set; }
        
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
        
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }
        
        [Display(Name = "User")]
        public int? UserId { get; set; }
        
        [Display(Name = "Project Tag")]
        [StringLength(50)]
        public string ProjectTag { get; set; }
        
        public List<WorkLogViewModel> Results { get; set; } = new List<WorkLogViewModel>();
        
        [Display(Name = "Total Results")]
        public int TotalResults { get; set; }
        
        // Pagination properties
        [Display(Name = "Page")]
        public int Page { get; set; } = 1;
        
        [Display(Name = "Page Size")]
        public int PageSize { get; set; } = 10;
        
        public int TotalPages => (int)Math.Ceiling((double)TotalResults / PageSize);
        
        // Additional filter properties
        [Display(Name = "Only Sent")]
        public bool? OnlySent { get; set; }
        
        [Display(Name = "Priority")]
        public string Priority { get; set; }
        
        public bool HasFilters => !string.IsNullOrWhiteSpace(Query) 
                                  || StartDate.HasValue 
                                  || EndDate.HasValue 
                                  || UserId.HasValue 
                                  || !string.IsNullOrWhiteSpace(ProjectTag)
                                  || OnlySent.HasValue
                                  || !string.IsNullOrWhiteSpace(Priority);
    }
}
