using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class Consumer : Controller
    {
        public IActionResult ConsumerView()
        {
            return View();
        }

        public IActionResult ConsumerUpdate()
        {
            return View();
        }
    }
}
