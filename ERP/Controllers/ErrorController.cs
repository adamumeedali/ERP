using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers
{
    [Route("Error")]
    public class ErrorController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {   
            return View();
        }
    }
}
