namespace ERP.Models
{
    public class Login
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string ReturnUrl { get; set; } 
    }
}
