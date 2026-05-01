using ERP.Models;

namespace ERP.Services
{
    public interface LoginService
    {  
        public User Login(string username, string password);  
        public User GetCustomerInfoByUsername(string username); 
        public bool VerifyPassword(string password,string hashpassowrd); 
        public void UpdateBadLoginCount(int Count, int userid);
        public void LockedUserAccount(int userid);
    }
}
