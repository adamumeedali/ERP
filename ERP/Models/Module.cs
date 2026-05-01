using System.ComponentModel.DataAnnotations;

namespace ERP.Models
{
    public class Module
    {
        public int ID { get; set; }
        public string? ModuleName { get; set; } 
        public string? SEName { get; set; }
        public bool Selected { get; set; }  
    }

    public class MenuItem
    {
        public string Url { get; set; }
        public string Icon { get; set; }
        public string ModuleName { get; set; }
    }



}
