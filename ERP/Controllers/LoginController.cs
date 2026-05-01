using ERP.Models;
using ERP.Services;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Principal;

namespace ERP.Controllers
{
    [Route("home")]
    [Route("login")]
    [Route("index")]
    public class LoginController : Controller
    {
        private readonly LoginService loginService;
        private readonly CommonService commonService;

        public LoginController(LoginService _loginService, CommonService _commonService)
        {
            loginService = _loginService;
            commonService = _commonService;
        }

        [Route("")]
        [Route("~/")]
        public IActionResult Index()
        {
            string? password = BCrypt.Net.BCrypt.HashPassword("Admin123"); 
            return View();
        }

        [HttpPost]
        [Route("signin_old")]
        public async Task<IActionResult> signin__(string username, string password)
        {
            if (username != null && password != null)
            {
                var login = loginService.Login(username, password);
                if (login != null)
                {
                    if (login.Username != null && login.Email != null)
                    {
                        bool CanAdd = login.Role.CanAdd;
                        bool CanEdit = login.Role.CanEdit;
                        bool CanDelete = login.Role.CanDelete;

                        List<Claim> claims = new List<Claim>();
                        claims.Add(new Claim(ClaimTypes.Name, login.Username));
                        claims.Add(new Claim("UserId", login.UserID.ToString()));
                        claims.Add(new Claim("WebsiteID", login.WebsiteID.ToString()));
                        claims.Add(new Claim("RoleID", login.RoleID.ToString()));
                        claims.Add(new Claim(ClaimTypes.Role, login.Role.RoleName));
                        claims.Add(new Claim("CanAdd", CanAdd.ToString()));
                        claims.Add(new Claim("CanEdit", CanEdit.ToString()));
                        claims.Add(new Claim("CanDelete", CanDelete.ToString()));
                        claims.Add(new Claim("UseCDN", login.Website.UseCDN.ToString()));
                        claims.Add(new Claim("LoadImageFrom_URL", login.Website.LoadImageFrom_URL.ToString()));
                        claims.Add(new Claim("AuraOperatorID", login.AuraOperatorID.ToString())); 

                        var MenuItem = commonService.GetModules(login.RoleID);

                        foreach (var item in MenuItem)
                        {
                            claims.Add(new Claim(item.SEName, item.Selected.ToString()));
                        }

                        HttpContext.Session.SetString("_UserName", login.Username);

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties() { });
                        return LocalRedirect("/Dashboard");
                    }
                    else
                    {
                        ViewBag.msg = "Invalid email address/password";
                        return View("Index");
                    }
                }
                else
                {
                    ViewBag.msg = "Invalid email address/password";
                    return View("Index");
                }
            }
            else
            {
                ViewBag.msg = "Invalid email address/password";
                return View("Index");
            }
        }

        [HttpPost]
        [Route("signin")]
        public async Task<IActionResult> signin(string username, string password)
        {
            const int maxFailedAttempts = 2; // Set the maximum number of allowed failed attempts

            if (username != null && password != null)
            {
                var login = loginService.GetCustomerInfoByUsername(username);
                TimeZoneInfo gstTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
                DateTime lockuntil = DateTime.MinValue;
                DateTime Currendate = DateTime.Now;


                if (login.LockedUntil != null)
                {
                    lockuntil = TimeZoneInfo.ConvertTimeFromUtc((DateTime)login.LockedUntil, gstTimeZone);
                    Currendate = TimeZoneInfo.ConvertTime(DateTime.Now, gstTimeZone); 
                }


                if (login != null)
                {                  
                    if (lockuntil > Currendate)
                    {
                        TimeSpan timeDifference = lockuntil - Currendate;
                        int minutesDifference = timeDifference.Minutes;  
                        double totalMinutesDifference = timeDifference.TotalMinutes;
                   
                        // Convert to TimeSpan
                        TimeSpan timeSpan = TimeSpan.FromMinutes(totalMinutesDifference); 
                        int minutes = timeSpan.Minutes; 
                        ViewBag.msg = $"Your account has been locked. Please try again after {minutes} minutes.";
                        return View("Index");
                    }

                    if (login.Username != null && login.Email != null)
                    {
                        if (loginService.VerifyPassword(password,login.Password))
                        {
                            bool CanAdd = login.Role.CanAdd;
                            bool CanEdit = login.Role.CanEdit;
                            bool CanDelete = login.Role.CanDelete; 
                            bool CanPartial = login.Role.CanPartial; 
                            bool CanFull = login.Role.CanFull;

                            List<Claim> claims = new List<Claim>();
                            claims.Add(new Claim(ClaimTypes.Name, login.Username));
                            claims.Add(new Claim("UserId", login.UserID.ToString()));
                            claims.Add(new Claim("WebsiteID", login.WebsiteID.ToString()));
                            claims.Add(new Claim("RoleID", login.RoleID.ToString()));
                            claims.Add(new Claim(ClaimTypes.Role, login.Role.RoleName));
                            claims.Add(new Claim("CanAdd", CanAdd.ToString()));
                            claims.Add(new Claim("CanEdit", CanEdit.ToString()));
                            claims.Add(new Claim("CanDelete", CanDelete.ToString()));

                            claims.Add(new Claim("CanPartial", CanPartial.ToString()));
                            claims.Add(new Claim("CanFull", CanFull.ToString()));


                            claims.Add(new Claim("UseCDN", login.Website.UseCDN.ToString()));
                            claims.Add(new Claim("LoadImageFrom_URL", login.Website.LoadImageFrom_URL.ToString()));
                            claims.Add(new Claim("AuraOperatorID", login.AuraOperatorID.ToString())); 
                            
                            var MenuItem = commonService.GetModules(login.RoleID);

                            foreach (var item in MenuItem)
                            {
                                claims.Add(new Claim(item.SEName, item.Selected.ToString()));
                            }

                            HttpContext.Session.SetString("_UserName", login.Username);

                            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var principal = new ClaimsPrincipal(identity);
                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties() { });
                            loginService.UpdateBadLoginCount(0, login.UserID);

                            return LocalRedirect("/Dashboard");
                        }
                        else
                        {
                            loginService.UpdateBadLoginCount(Convert.ToInt32(login.BadLoginCount)+1, login.UserID);
                            
                            if (Convert.ToInt32(login.BadLoginCount+1) > maxFailedAttempts)
                            {
                                loginService.LockedUserAccount(login.UserID);
                                ViewBag.msg = "Your account has been locked. Please try again after 15 minutes.";
                                return View("Index");
                            }

                            ViewBag.msg = "Invalid email address/password";
                            return View("Index");
                        }
                    }
                    else
                    { 
                        ViewBag.msg = "Invalid email address/password";
                        return View("Index");
                    }
                }
                else
                { 
                    ViewBag.msg = "Invalid email address/password";
                    return View("Index");
                }
            }
            else
            {
                ViewBag.msg = "Invalid email address/password";
                return View("Index");
            }
        }

        [Route("signout")]
        public async Task<IActionResult> signout()
        {
            HttpContext.Session.Remove("_UserName");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return LocalRedirect("/");
        }
    }
}
