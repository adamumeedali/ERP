using ERP.Models;
using ERP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Project;

namespace ERP.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("role")]
    public class RoleController : Controller
    {
        private UserService role;

        public RoleController(UserService _role)
        {
            role = _role;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            List<Role> roles = role.GetRoles();
             
            return View(roles);
        }


        [HttpGet]
        [Route("Add")]
        [Authorize(Roles = "Admin")]
        public ActionResult Add()
        {
            var model = new Role
            {
                Modules  = role.GetModules(0)
            };

            return View(model);
        }

        [HttpPost]
        [Route("Add")]
        public IActionResult Add(Role _role)
        {
            if (!ModelState.IsValid)
            {
                return View(_role);
            }

            role.InsertRole(_role);
            return RedirectToAction("Index");            
        }

        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(int id)
        {
            Role roles = role.GetRoleByID(id);
            return View(roles);
        }

        [HttpPost]
        [Route("Edit")]
        public ActionResult Edit(Role _role)
        {
            if (!ModelState.IsValid)
            {
                return View(_role);
            }
             
            role.UpdateRole(_role);
            return RedirectToAction("Index");
        }
    }
}
