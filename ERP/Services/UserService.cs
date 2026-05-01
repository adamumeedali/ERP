using ERP.Models;
using Google.Cloud.PubSub.V1;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace ERP.Services
{
    public class UserService
    {
        DB database = new DB();

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CommonService _commonService;
        public UserService(IHttpContextAccessor httpContextAccessor, CommonService commonService)
        {
            _httpContextAccessor = httpContextAccessor;
            _commonService = commonService;
        }

        #region Role
        public List<Role> GetRoles()
        {
            List<Role> listRole = new List<Role>();
            try
            {
                DataTable dt = new DataTable();
                dt = database.GetDataTable("GetRoles");

                foreach (DataRow dr in dt.Rows)
                {
                    Role objRole = new Role();
                    objRole.CanAdd = Convert.ToBoolean(dr["CanAdd"].ToString());
                    objRole.CanView = Convert.ToBoolean(dr["CanView"].ToString());
                    objRole.CanEdit = Convert.ToBoolean(dr["CanEdit"].ToString());
                    objRole.CanDelete = Convert.ToBoolean(dr["CanDelete"].ToString());
                    objRole.RoleName = dr["RoleName"].ToString();
                    objRole.RoleID = Convert.ToInt32(dr["RoleID"]);
                    listRole.Add(objRole);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
            }

            return listRole;
        }

        public Role GetRoleByID(int RoleID)
        {
            Role objRole = new Role();
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                        new SqlParameter("@RoleID", RoleID)
                };

                DataTable dt = new DataTable();
                dt = database.GetDatatableBySpWithParams("GetRoleByID", param);

                foreach (DataRow dr in dt.Rows)
                {
                    objRole.CanAdd = Convert.ToBoolean(dr["CanAdd"].ToString());
                    objRole.CanView = Convert.ToBoolean(dr["CanView"].ToString());
                    objRole.CanEdit = Convert.ToBoolean(dr["CanEdit"].ToString());
                    objRole.CanDelete = Convert.ToBoolean(dr["CanDelete"].ToString());
                    objRole.CanPartial = Convert.ToBoolean(dr["CanPartial"].ToString());
                    objRole.CanFull = Convert.ToBoolean(dr["CanFull"].ToString());
                     
                    objRole.RoleName = dr["RoleName"].ToString();
                    objRole.RoleID = Convert.ToInt32(dr["RoleID"]);
                }
                objRole.Modules = GetModules(RoleID);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
            }

            return objRole;
        }

        public void InsertRole(Role _role)
        {
            try
            {
                string insertQuery = "InsertRole @RoleName , @CanAdd , @CanEdit, @CanView, @CanDelete,@Canpartial , @Canfull ";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@RoleName", _role.RoleName),
                    new SqlParameter("@CanAdd",  _role.CanAdd),
                    new SqlParameter("@CanEdit", _role.CanEdit),
                    new SqlParameter("@CanView",  _role.CanView),
                    new SqlParameter("@CanDelete", _role.CanDelete),
                    new SqlParameter("@Canpartial", _role.CanPartial),
                    new SqlParameter("@Canfull", _role.CanFull)
                };

                object roleID = database.ExecuteValue(insertQuery, parameters);

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@RoleID", roleID)
                };

                database.ExecuteSQL("DeleteRoleModulePer @RoleID ", param);

                foreach (var item in _role.Modules)
                {
                    if (item.Selected)
                    {
                        string insertmoduleper = "InsertRoleModulePer @RoleID , @ModuleID  ";

                        SqlParameter[] moduleparam = new SqlParameter[]
                        {
                            new SqlParameter("@RoleID", roleID),
                            new SqlParameter("@ModuleID",  item.ID)
                        };

                        object module = database.ExecuteValue(insertmoduleper, moduleparam);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateRole(Role _role)
        {
            try
            {
                string insertQuery = "UpdateRole  @RoleID, @RoleName , @CanAdd , @CanEdit, @CanView, @CanDelete, @Canpartial , @Canfull ";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@RoleID", _role.RoleID),
                    new SqlParameter("@RoleName", _role.RoleName),
                    new SqlParameter("@CanAdd",  _role.CanAdd),
                    new SqlParameter("@CanEdit", _role.CanEdit),
                    new SqlParameter("@CanView",  _role.CanView),
                    new SqlParameter("@CanDelete", _role.CanDelete),
                    new SqlParameter("@Canpartial", _role.CanPartial),
                    new SqlParameter("@Canfull", _role.CanFull)
                };

                object insertedIdentity = database.ExecuteValue(insertQuery, parameters);

                SqlParameter[] param = new SqlParameter[]
                 {
                        new SqlParameter("@RoleID", _role.RoleID)
                 };

                database.ExecuteSQL("DeleteRoleModulePer @RoleID ", param);

                foreach (var item in _role.Modules)
                {
                    if (item.Selected)
                    {
                        string insertmoduleper = "InsertRoleModulePer @RoleID , @ModuleID  ";

                        SqlParameter[] moduleparam = new SqlParameter[]
                        {
                            new SqlParameter("@RoleID", _role.RoleID),
                            new SqlParameter("@ModuleID",  item.ID)
                        };

                        object module = database.ExecuteValue(insertmoduleper, moduleparam);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region Website
        public List<Website> GetWebsites()
        {
            List<Website> listWebsite = new List<Website>();
            try
            {
                int websiteID;
                int userID = GetLoginUserID(out websiteID);
                var roleClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

                DataTable dt = new DataTable();

                if (!string.IsNullOrEmpty(roleClaim) && roleClaim.Equals("Admin"))
                {
                    dt = database.GetDataTable("GetAllWebsite");
                }
                else
                {
                    SqlParameter[] param = new SqlParameter[]
                    {
                        new SqlParameter("@WebsiteID", websiteID)
                    };

                    dt = database.GetDatatableBySpWithParams("GetAllWebsite", param);
                }

                foreach (DataRow dr in dt.Rows)
                {
                    Website objWebsite = new Website();
                    objWebsite.WebsiteURL = dr["WebsiteURL"].ToString();
                    objWebsite.WebsiteName = dr["WebsiteName"].ToString();
                    objWebsite.WebsiteID = Convert.ToInt32(dr["WebsiteID"]); 
                    objWebsite.LoadImageFrom_URL = dr["LoadImageFrom_URL"].ToString();
                    objWebsite.UseCDN = Convert.ToBoolean(dr["UseCDN"].ToString()); 
                    listWebsite.Add(objWebsite);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
            }

            return listWebsite;
        }

        public List<Module> GetModules(int RoleID)
        {
            return _commonService.GetModules(RoleID);
        }
        public Website GetWebsiteByID(int ID)
        {
            Website objWebsite = new Website();
            try
            {
                DataTable dt = new DataTable();
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@ID", ID)
                };

                dt = database.GetDatatableBySpWithParams("GetWebsiteByID", param);

                foreach (DataRow dr in dt.Rows)
                {
                    objWebsite.WebsiteURL = dr["WebsiteURL"].ToString();
                    objWebsite.WebsiteName = dr["WebsiteName"].ToString();
                    objWebsite.WebsiteID = Convert.ToInt32(dr["WebsiteID"]);
                    objWebsite.LoadImageFrom_URL = dr["LoadImageFrom_URL"].ToString();
                    objWebsite.UseCDN = Convert.ToBoolean(dr["UseCDN"].ToString());
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
            }

            return objWebsite;
        }
        public void InsertWebsite(Website _website)
        {
            try
            {
                int websiteID;
                int userID = GetLoginUserID(out websiteID);
                string insertQuery = " InsertWebsite @WebsiteName , @WebsiteURL , @Created_By,@LoadImageFrom_URL,@UseCDN ";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@WebsiteName",_website.WebsiteName),
                    new SqlParameter("@WebsiteURL", _website.WebsiteURL), 
                    new SqlParameter("@LoadImageFrom_URL", _website.LoadImageFrom_URL),
                    new SqlParameter("@UseCDN", _website.UseCDN),
                    new SqlParameter("@Created_By", userID)
                }; 
                object insertedIdentity = database.ExecuteValue(insertQuery, parameters); 
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateWebsite(Website _website)
        {
            try
            {
                int websiteID;
                int userID = GetLoginUserID(out websiteID);
                string insertQuery = " UpdateWebsite @WebsiteID, @WebsiteName, @WebsiteURL, @Updated_By,@LoadImageFrom_URL,@UseCDN ";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@WebsiteID",_website.WebsiteID),
                    new SqlParameter("@WebsiteName", _website.WebsiteName),
                    new SqlParameter("@WebsiteURL", _website.WebsiteURL),
                    new SqlParameter("@Updated_By", userID),
                    new SqlParameter("@LoadImageFrom_URL", _website.LoadImageFrom_URL),
                    new SqlParameter("@UseCDN", _website.UseCDN),
                };

                object insertedIdentity = database.ExecuteValue(insertQuery, parameters);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region User

        public List<User> GetAllUser()
        {
            List<User> listUser = new List<User>();
            try
            {
                DataTable dt = new DataTable();
                dt = database.GetDataTable("GetUsers");

                foreach (DataRow dr in dt.Rows)
                {
                    User objUser = new User();

                    objUser.UserID = Convert.ToInt32(dr["UserID"]);
                    objUser.RoleID = Convert.ToInt32(dr["RoleID"]);
                    objUser.WebsiteID = Convert.ToInt32(dr["WebsiteID"]);
                    objUser.IsActive = Convert.ToBoolean(dr["IsActive"]);

                    objUser.Email = dr["Email"].ToString();
                    objUser.Username = dr["Username"].ToString();
                    objUser.Role = new Role
                    {
                        RoleName = dr["RoleName"].ToString()
                    };
                    objUser.Website = new Website
                    {
                        WebsiteName = dr["WebsiteName"].ToString()
                    };

                    listUser.Add(objUser);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
            }

            return listUser;
        }

        public User GetUserByID(int id)
        {
            User objUser = new User();
            try
            {
                DataTable dt = new DataTable();
                SqlParameter[] param = new SqlParameter[]
                 {
                    new SqlParameter("@UserID", id)
                 };

                dt = database.GetDatatableBySpWithParams("GetUserByID", param);

                foreach (DataRow dr in dt.Rows)
                {
                    objUser.UserID = Convert.ToInt32(dr["UserID"]);
                    objUser.RoleID = Convert.ToInt32(dr["RoleID"]);
                    objUser.WebsiteID = Convert.ToInt32(dr["WebsiteID"]);
                    objUser.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    objUser.Email = dr["Email"].ToString();
                    objUser.Username = dr["Username"].ToString();
                    objUser.Role = new Role
                    {
                        RoleName = dr["RoleName"].ToString()
                    };
                    objUser.Website = new Website
                    {
                        WebsiteName = dr["WebsiteName"].ToString()
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }
            return objUser;
        }

        public string CreateUser(User user)
        {
            string result = "OK";
            try
            {
                string? username = user.Username;
                string? email = user.Email;
                string? password = HashPassword(user.Password);
                int Websiteid = user.WebsiteID;
                int Roleid = user.RoleID;
                bool isActive = user.IsActive;

                int websiteID;
                int userID = GetLoginUserID(out websiteID);

                if (!IsUsernameExists(username))
                {
                    string insertQuery = "InsertUser @Username, @Password , @Email , @WebsiteID  , @RoleID , @IsActive , @Created_By ";

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Username", username),
                        new SqlParameter("@Password", password),
                        new SqlParameter("@Email", email),
                        new SqlParameter("@WebsiteID", Websiteid),
                        new SqlParameter("@RoleID", Roleid),
                        new SqlParameter("@IsActive", (isActive ? 1 : 0)),
                        new SqlParameter("@Created_By",userID)
                    };

                    object insertedIdentity = database.ExecuteValue(insertQuery, parameters);
                }
                else
                {
                    result = "User Name Already Exists";
                }

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public bool IsUsernameExists(string username, int userID = 0)
        {
            string insertQuery = "IsUsernameExists @Username, @UserID ";

            SqlParameter[] parameters = new SqlParameter[]
            {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@UserID", userID)
            };

            object usernamecount = database.ExecuteValue(insertQuery, parameters);
            int count = Convert.ToInt32(usernamecount);
            return count > 0;
        }
        public bool IsEmailExists(string email)
        {
            string insertQuery = "IsEmailExists @Email ";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", email),
            };

            object emailcount = database.ExecuteValue(insertQuery, parameters);

            int count = Convert.ToInt32(emailcount);
            return count > 0;
        }

        public string UpdateUser(User user)
        {
            string result = "OK";
            try
            {
                int userId = Convert.ToInt32(user.UserID);
                string? username = user.Username;
                string? email = user.Email;
                string? password = HashPassword(user.Password);
                int Websiteid = user.WebsiteID;
                int Roleid = user.RoleID;
                bool isActive = user.IsActive;

                int websiteID_v1;
                int user_ID = GetLoginUserID(out websiteID_v1);
                if (!IsUsernameExists(username, user.UserID))
                {
                    string insertQuery = "UpdateUser @UserID, @Username,@Password,@Email ,@WebsiteID, @RoleID,@IsActive,@Updated_By ";

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                            new SqlParameter("@UserID", userId),
                            new SqlParameter("@Username", username),
                            new SqlParameter("@Password", password),
                            new SqlParameter("@Email", email),
                            new SqlParameter("@WebsiteID", Websiteid),
                            new SqlParameter("@RoleID", Roleid),
                            new SqlParameter("@IsActive", (isActive ? 1 : 0)),
                            new SqlParameter("@Updated_By",user_ID)
                    };
                    object insertedIdentity = database.ExecuteValue(insertQuery, parameters);
                }
                else
                {
                    result = "User Name Already Exists";
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }
        #endregion

        #region Password Hash
        public string HashPassword(string password)
        {
            try
            {
                return BCrypt.Net.BCrypt.HashPassword(password);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public bool VerifyHashedPassword(string providedPassword, string hashedPassword)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
        public int GetLoginUserID(out int WebsiteID)
        {
            WebsiteID = 0;
            int User_ID = 0;
            try
            {
                if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                {
                    string userId = _httpContextAccessor.HttpContext.User.FindFirstValue("UserId");
                    string webID = _httpContextAccessor.HttpContext.User.FindFirstValue("WebsiteID");

                    if (int.TryParse(userId, out int userIdInt) && int.TryParse(webID, out WebsiteID))
                    {
                        return userIdInt;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return User_ID;
        }
    }
}
