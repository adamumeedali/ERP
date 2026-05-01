using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ERP.Models
{
    public class User
    {
        public int UserID { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username must be between {2} and {1} characters.", MinimumLength = 3)]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, ErrorMessage = "Password must be between {2} and {1} characters.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Website")]
        public int WebsiteID { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Created On")]
        [DataType(DataType.Date)]
        public DateTime Created_On { get; set; }

        [Display(Name = "Created By")]
        public int Created_By { get; set; }

        [Display(Name = "Updated On")]
        [DataType(DataType.Date)]
        public DateTime? Updated_On { get; set; }

        [Display(Name = "Updated By")]
        public int? Updated_By { get; set; }

        [Display(Name = "Role")]
        public int RoleID { get; set; }

        // Navigation properties
        public Website? Website { get; set; }
        public Role? Role { get; set; }
        public List<Module>? Modules { get; set; } 
        public string? AuraOperatorID { get; set; }  
        public DateTime? LockedUntil { get; set; } = DateTime.MinValue;
        public int? BadLoginCount { get; set; } = 0;

    }
}
