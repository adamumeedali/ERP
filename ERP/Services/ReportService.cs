using Amazon.Runtime.Internal.Util;
using ERP.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Security.Claims;

namespace ERP.Services
{
    public class ReportService
    {
        DB database = new DB();
        private readonly CommonService _commonService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ReportService(IHttpContextAccessor httpContextAccessor, CommonService commonService)
        {
            _httpContextAccessor = httpContextAccessor;
            _commonService = commonService;
        }

        public List<Reports> Report_ClientWithReference()
        {
            List<Reports> list = new List<Reports>();

            try
            {
                int websiteID;
                int userID = _commonService.GetLoginUserID(out websiteID);

                DataTable dt = new DataTable();

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@FromDate", websiteID),
                    new SqlParameter("@ToDate", websiteID)
                };

                dt = database.GetDatatableBySpWithParams("Report_Client_With_Reference", param);

                foreach (DataRow dr in dt.Rows)
                {
                    Reports objReport = new Reports();
                    objReport.UserName = dr["UserName"].ToString();

                    objReport.UserID = dr["UserID"].ToString();
                    objReport.PhoneNumber = dr["PhoneNumber"].ToString();
                    objReport.Source = dr["Source"].ToString();
                    objReport.Medium = dr["Medium"].ToString();
                    objReport.Campaign = dr["Campaign"].ToString();


                    list.Add(objReport);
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
