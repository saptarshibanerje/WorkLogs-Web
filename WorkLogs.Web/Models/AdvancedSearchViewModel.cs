using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class AdvancedSearchViewModel
    {
        [Display(Name = "Search Query")]
        public string Query { get; set; }

        [Display(Name = "Date From")]
        [DataType(DataType.Date)]
        public DateTime? DateFrom { get; set; }

        [Display(Name = "Date To")]
        [DataType(DataType.Date)]
        public DateTime? DateTo { get; set; }

        [Display(Name = "Author")]
        public int? AuthorId { get; set; }

        [Display(Name = "Template")]
        public int? TemplateId { get; set; }

        [Display(Name = "Section")]
        public string Section { get; set; }

        [Display(Name = "Tags")]
        public List<string> Tags { get; set; } = new List<string>();

        [Display(Name = "Priority")]
        public string Priority { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Include Archived")]
        public bool IncludeArchived { get; set; } = false;

        [Display(Name = "Sort By")]
        public string SortBy { get; set; } = "Date";

        [Display(Name = "Sort Direction")]
        public string SortDirection { get; set; } = "Desc";

        // Results
        public List<WorkLogViewModel> Results { get; set; } = new List<WorkLogViewModel>();

        public int TotalResults { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 20;

        public int TotalPages => (int)Math.Ceiling((double)TotalResults / PageSize);

        // Available options for dropdowns
        public List<UserViewModel> AvailableAuthors { get; set; } = new List<UserViewModel>();
        public List<TemplateViewModel> AvailableTemplates { get; set; } = new List<TemplateViewModel>();
        public List<string> AvailableTags { get; set; } = new List<string>();
    }
}
