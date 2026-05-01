using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ERP.Models
{
    public class Role
    {
        public int RoleID { get; set; }

        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(50, ErrorMessage = "Role name must be between {2} and {1} characters.", MinimumLength = 3)]
        [DisplayName("Role Name")]
        public string RoleName { get; set; }
         
        [DisplayName("Can Add")]
        public bool CanAdd { get; set; }

        [DisplayName("Can Edit")]
        public bool CanEdit { get; set; }

        [DisplayName("Can View")]
        public bool? CanView { get; set; } = false;

        [DisplayName("Can Delete")]
        public bool CanDelete { get; set; }  

        [DisplayName("Can Partial")]
        public bool CanPartial { get; set; } = false;

        [DisplayName("Can Full")]
        public bool CanFull { get; set; } = false;
        public List<Module>? Modules { get; set; }
         
    }
}
