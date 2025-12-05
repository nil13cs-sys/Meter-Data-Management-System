using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class User : Controller
    {
        public IActionResult UserView()
        {
            return View();
        }
    }
}
