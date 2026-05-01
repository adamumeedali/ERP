using ERP.Models;
using ERP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

namespace ERP.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("user")]
    public class UserController : Controller
    {
        private UserService user;

        public UserController(UserService _user)
        {
            user = _user;
        }

        [Route("")]
        [Route("index")]
        
        public IActionResult Index()
        {
            List<User> users = user.GetAllUser();
            return View(users);
        }

        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            loadDropdown();
            return View();
        }

        [HttpPost]
        [Route("Add")]
        public IActionResult Add(User _user)
        {
            if (!ModelState.IsValid)
            {
                loadDropdown();
                return View(_user);
            }

           string result =  user.CreateUser(_user);

            if (!result.Equals("OK"))
            {
                loadDropdown();
                TempData["ErrorMessage"] = result;
                return View(_user);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(int id)
        {
            loadDropdown();
            User web = user.GetUserByID(id);
            return View(web);
        }

        [HttpPost]
        [Route("Edit")]
        public ActionResult Edit(User _user)
        {
            if (!ModelState.IsValid)
            {
                loadDropdown();
                return View("Edit", _user);
            }

            string result = user.UpdateUser(_user);

            if (!result.Equals("OK"))
            {
                loadDropdown();
                TempData["ErrorMessage"] = result;
                return View("Edit", _user);
            }

          
            return RedirectToAction("Index");
        }

        public void loadDropdown()
        {
            List<Role> listRoles = user.GetRoles();
            ViewBag.Roles = new SelectList(listRoles, "RoleID", "RoleName");

            List<Website> listweb = user.GetWebsites();
            ViewBag.Websites = new SelectList(listweb, "WebsiteID", "WebsiteName");
        }
    }
}
