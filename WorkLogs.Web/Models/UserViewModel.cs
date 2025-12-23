using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WorkLogs.Web.Models
{
    public class UserViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "Username")]
        public string Username { get; set; }
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }
        
        [Required]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Full Name")]
        public string Name { get; set; }
        
        [StringLength(100)]
        [Display(Name = "Job Title")]
        public string Title { get; set; }
        
        [StringLength(100)]
        [Display(Name = "Department")]
        public string Department { get; set; }
        
        [Display(Name = "Manager ID")]
        public int? ManagerId { get; set; }
        
        [Display(Name = "Manager Name")]
        public string ManagerName { get; set; }
        
        [Display(Name = "Active")]
        public bool IsActive { get; set; }
        
        [Display(Name = "Subordinates")]
        public List<UserViewModel> Subordinates { get; set; } = new List<UserViewModel>();
        
        // Additional properties for password (used in create/edit)
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        [Display(Name = "Password")]
        public string Password { get; set; }
        
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
        
        // Computed properties
        public int SubordinateCount => Subordinates?.Count ?? 0;
        
        public string DisplayName => !string.IsNullOrEmpty(Name) ? Name : Username;
    }
}
