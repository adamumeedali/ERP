using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ERP.Models
{
    public class Website
    {
        public int WebsiteID { get; set; }

        [Required(ErrorMessage = "Website name is required.")]
        [StringLength(250, ErrorMessage = "Website name must be between {2} and {1} characters.", MinimumLength = 3)]
        [DisplayName("Website Name")]
        public string WebsiteName { get; set; }

        [Required(ErrorMessage = "Website URL is required.")]
        [StringLength(200, ErrorMessage = "Website URL must be between {2} and {1} characters.", MinimumLength = 5)]
        [DisplayName("Website URL")]
        public string WebsiteURL { get; set; }

        [DisplayName("Load Image From (URL)")]
        [Required(ErrorMessage = "Load Image From URL is required.")]
        public string LoadImageFrom_URL { get; set; }

        [DisplayName("Use CDN")]
        public bool UseCDN { get; set; }

        [DisplayName("Created On")]
        public DateTime Created_On { get; set; } = DateTime.Now;

        [DisplayName("Created By")]
        public int Created_By { get; set; }

        [DisplayName("Updated On")]
        public DateTime? Updated_On { get; set; }

        [DisplayName("Updated By")]
        public int? Updated_By { get; set; }
    }
}
