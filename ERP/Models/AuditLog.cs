namespace ERP.Models
{
    public class AuditLog
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public int WebsiteID { get; set; }
        public int EntityID { get; set; }
        public string UserName { get; set; }
        public string ModuleName { get; set; }
        public string OperationType { get; set; }
        public string Activity { get; set; }
        public DateTime Created_On { get; set; } 
        public Website website { get; set; }
    }
}
