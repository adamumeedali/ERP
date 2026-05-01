using ERP.Models;
using ERP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ERP.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("auditlog")]
    public class AuditlogController : Controller
    {
        private readonly AuditlogService _auditlogService;
        public AuditlogController(AuditlogService auditlogService)
        {
            _auditlogService = auditlogService;
        }

        [Route("")]
        [Route("index")] 
        public IActionResult Index()
        {
            ViewBag.PageTitle = "AuditLog Management";
            List<AuditLog> viewModelList = new List<AuditLog>();

            try
            {
                viewModelList = _auditlogService.GetAlllog();
            }
            catch (Exception)
            {
                throw;
            }

            return View(viewModelList);
        }

    }
}
