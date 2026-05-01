using ERP.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;
using static Google.Cloud.Firestore.V1.StructuredAggregationQuery.Types.Aggregation.Types;

namespace ERP.Services
{
    public class LoginServiceImpt : LoginService
    {
        private UserService userservice;

        DB database = new DB();
        SqlConnection con = null;
        public LoginServiceImpt(UserService _user)
        {
            userservice = _user;
            con = new SqlConnection(database.GetDBConn_v1());
        }

        public User GetCustomerInfoByUsername(string username)
        {
            IDataReader dr = null;
            User _user = new User();
            try
            { 
                SqlParameter[] param = new SqlParameter[]
                {
                     new SqlParameter("@Username",username)
                };
                database.CheckDBState(con);
                dr = database.GetRS(" LoginUser @Username ", param, con);

                using (dr)
                {
                    while (dr.Read())
                    {
                        _user.Password = dr["Password"].ToString();
                        _user.LockedUntil = dr["LockedUntil"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(dr["LockedUntil"]) : null;  
                        _user.BadLoginCount = Convert.ToInt32(dr["BadLoginCount"]);
                         
                        _user.UserID = Convert.ToInt32(dr["UserID"]);
                        _user.RoleID = Convert.ToInt32(dr["RoleID"]);
                        _user.WebsiteID = Convert.ToInt32(dr["WebsiteID"]);
                        _user.Website = new Website
                        {
                            LoadImageFrom_URL = dr["LoadImageFrom_URL"].ToString(),
                            UseCDN = Convert.ToBoolean(dr["UseCDN"]),
                        };
                        _user.Role = new Role
                        {
                            RoleName = dr["RoleName"].ToString(),
                            CanAdd = Convert.ToBoolean(dr["CanAdd"]),
                            CanEdit = Convert.ToBoolean(dr["CanEdit"]),
                            CanView = Convert.ToBoolean(dr["CanView"]),
                            CanDelete = Convert.ToBoolean(dr["CanDelete"]),
                            CanPartial = Convert.ToBoolean(dr["CanPartial"]),
                            CanFull = Convert.ToBoolean(dr["CanFull"]),
                        };
                        _user.Email = dr["Email"].ToString();
                        _user.Username = dr["Username"].ToString();
                        _user.AuraOperatorID = dr["AuraOperatorID"].ToString();
                    }
                }

                return _user;
            }
            catch (Exception)
            {
                throw;
            }  
        }

        public void LockedUserAccount(int userid)
        {
            string UpdateImageName = " LockAccount  @UserID ";
            SqlParameter[] Imageparameters = new SqlParameter[]
            { 
                                new SqlParameter("@UserID", userid)
            };
            database.ExecuteValue(UpdateImageName, Imageparameters);
        }

        public User Login(string username, string password)
        {
            IDataReader dr = null;
            User _user = new User();
            try
            { 
                SqlParameter[] param = new SqlParameter[]
                {
                     new SqlParameter("@Username",username)
                };
                database.CheckDBState(con);
                dr = database.GetRS(" LoginUser @Username ", param, con);

                using (dr)
                {
                    while (dr.Read())
                    {
                        _user.Password = dr["Password"].ToString();

                        if (userservice.VerifyHashedPassword(_user.Password, password))
                        {
                            _user.UserID = Convert.ToInt32(dr["UserID"]);
                            _user.RoleID = Convert.ToInt32(dr["RoleID"]);
                            _user.WebsiteID = Convert.ToInt32(dr["WebsiteID"]);
                            _user.Website = new Website
                            {
                                LoadImageFrom_URL = dr["LoadImageFrom_URL"].ToString(),
                                UseCDN = Convert.ToBoolean(dr["UseCDN"]),
                            };
                            _user.Role = new Role
                            {
                                RoleName = dr["RoleName"].ToString(),
                                CanAdd = Convert.ToBoolean(dr["CanAdd"]),
                                CanEdit = Convert.ToBoolean(dr["CanEdit"]),
                                CanView = Convert.ToBoolean(dr["CanView"]),
                                CanDelete = Convert.ToBoolean(dr["CanDelete"])
                            };
                            _user.Email = dr["Email"].ToString();
                            _user.Username = dr["Username"].ToString();
                            _user.AuraOperatorID = dr["AuraOperatorID"].ToString();
                        }
                        else
                        {
                            _user = null;
                        }
                    }
                }

                return _user;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
            }

            return _user;
        }

        public void UpdateBadLoginCount(int Count, int userid)
        { 
            string UpdateImageName = " UpdateBadLoginCount   @Count, @UserID ";
            SqlParameter[] Imageparameters = new SqlParameter[]
            {
                                new SqlParameter("@Count", Count),
                                new SqlParameter("@UserID", userid)
            };
            database.ExecuteValue(UpdateImageName, Imageparameters);
        }

        public bool VerifyPassword(string password, string hashpassowrd)
        {
            if (userservice.VerifyHashedPassword(password, hashpassowrd))
            {
                return true;
            }
            return false;
        }
    }
}
