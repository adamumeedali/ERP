using ERP.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace ERP.Services
{
    public class WebsiteSettings
    {
        DB database = new DB();
        private readonly IHttpContextAccessor _httpContextAccessor;
        public string AwsAccessKeyId { get; set; }
        public string AwsSecretAccessKey { get; set; }
        public string BucketName { get; set; }
        public string CDNApiKey { get; set; }
        public string StorageZoneName { get; set; }
        public string Folder { get; set; }
        public string APIEndpoint { get; set; }        

        public WebsiteSettings(IHttpContextAccessor httpContextAccessor)
        {
            try
            {
                _httpContextAccessor = httpContextAccessor;
                this.database = database; // Assuming you have a field to store the database service.

                string webID = _httpContextAccessor.HttpContext.User.FindFirstValue("WebsiteID");
                if (int.TryParse(webID, out int websiteid))
                {
                    SqlParameter[] param = new SqlParameter[]
                        {
                        new SqlParameter("@WebsiteID", websiteid)
                        };

                    DataTable dt = database.GetDatatableBySpWithParams("GetS3Keys", param);

                    if (dt.Rows.Count > 0)
                    {
                        AwsAccessKeyId = dt.Rows[0]["AwsAccessKeyId"].ToString();
                        AwsSecretAccessKey = dt.Rows[0]["AwsSecretAccessKey"].ToString();
                        BucketName = dt.Rows[0]["BucketName"].ToString();
                        CDNApiKey = dt.Rows[0]["CDNApiKey"].ToString();
                        StorageZoneName = dt.Rows[0]["StorageZoneName"].ToString();
                        Folder = dt.Rows[0]["Folder"].ToString();
                        APIEndpoint = dt.Rows[0]["APIEndpoint"].ToString();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
