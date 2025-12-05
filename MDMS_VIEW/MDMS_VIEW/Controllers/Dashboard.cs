using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class Dashboard : Controller
    {
        public IActionResult DashboardView()
        {
            return View();
        }
    }
}
