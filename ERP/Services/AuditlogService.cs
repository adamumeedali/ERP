using ERP.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace ERP.Services
{
    public class AuditlogService
    {
        DB database = new DB();
        public List<AuditLog> GetAlllog()
        {
            List<AuditLog> list = new List<AuditLog>();

            try
            {
                DataTable dt = new DataTable();

                dt = database.GetDataTable("GetAuditLogs");

                foreach (DataRow dr in dt.Rows)
                {
                    AuditLog objAuditLog = new AuditLog();
                    objAuditLog.ID = Convert.ToInt32(dr["ID"]);
                    objAuditLog.UserID = Convert.ToInt32(dr["UserID"]);
                    objAuditLog.WebsiteID = Convert.ToInt32(dr["WebsiteID"]);
                    objAuditLog.EntityID = Convert.ToInt32(dr["EntityID"]);
                    objAuditLog.UserName = dr["UserName"].ToString();
                    objAuditLog.ModuleName = dr["ModuleName"].ToString();
                    objAuditLog.OperationType = dr["OperationType"].ToString();
                    objAuditLog.Activity = dr["Activity"].ToString();   

                    TimeZoneInfo uaeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");  

                    objAuditLog.Created_On = ((DateTime)dr["Created_On"]).ToLocalTime();


                    objAuditLog.website = new Website
                    {
                        WebsiteName = dr["WebsiteName"].ToString(),
                        WebsiteURL = dr["WebsiteURL"].ToString()
                    };
                    list.Add(objAuditLog);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }
    }
}
