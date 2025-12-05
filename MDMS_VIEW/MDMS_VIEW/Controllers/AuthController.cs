using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult SignUp()
        {
            return View();
        }
    }
}
