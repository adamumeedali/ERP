using ERP.Models;
using ERP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ERP.Controllers
{
    [Authorize]
    [Route("website")]
    public class WebsiteController : Controller
    {
        private UserService website;

        public WebsiteController(UserService _website)
        {
            website = _website;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            List<Website> roles = website.GetWebsites();
            return View(roles);
        }

        [HttpGet]
        [Route("Add")]
        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [Route("Add")]
        [Authorize(Roles = "Admin")]
        public IActionResult Add(Website _website)
        {
            if (!ModelState.IsValid)
            {
                return View(_website);
            }

            website.InsertWebsite(_website);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("Edit")]
        [Authorize(Policy = "CanEdit")]
        public IActionResult Edit(int id)
        {
            Website web = website.GetWebsiteByID(id);
            return View(web);
        }

        [HttpPost]
        [Route("Edit")]
        [Authorize(Policy = "CanEdit")]
        public ActionResult Edit(Website _website)
        {
            if (!ModelState.IsValid)
            {
                return View(_website);
            }

            website.UpdateWebsite(_website);
            return RedirectToAction("Index");
        }
    }
}
