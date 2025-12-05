using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class TariffList : Controller
    {
        public IActionResult TariffListView()
        {
            return View();
        }
    }
}
