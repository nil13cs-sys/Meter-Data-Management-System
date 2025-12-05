using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class Request : Controller
    {
        public IActionResult RequestAdminView()
        {
            return View();
        }
        public IActionResult RequestConsumerView()
        {
            return View();
        }
    }
}
