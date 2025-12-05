using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class ConsumerMeter : Controller
    {
        public IActionResult ConsumerMeterView()
        {
            return View();
        }
    }
}
