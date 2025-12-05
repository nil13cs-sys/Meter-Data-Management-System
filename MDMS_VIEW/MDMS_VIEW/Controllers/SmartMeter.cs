using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class SmartMeter : Controller
    {
        public IActionResult MeterView()
        {
            return View();
        }
    }
}
