using System.ComponentModel.DataAnnotations;

namespace ERP.Models
{
    public class Report_Parameters
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class Reports
    {       
        public string UserName { get; set; }
        public string UserID { get; set; }
        
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } 
        public string Source { get; set; }
        public string Medium { get; set; }
        public string Campaign { get; set; }

        [Display(Name = "First Deposit")]
        public Decimal FirstDeposit { get; set; }

        [Display(Name = "First Deposit On")]
        public DateTime FirstDepositOn { get; set; }

        [Display(Name = "Registration Date")]
        public DateTime RegistrationDate { get; set; }

        [Display(Name = "Number Of Deposited")]
        public int NumberOfDeposited { get; set; }

        [Display(Name = "Total Deposit")]
        public Decimal TotalDeposit { get; set; }
    }
}
