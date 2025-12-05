using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class ConsumerWallet : Controller
    {
        public IActionResult ConsumerWalletView()
        {
            return View();
        }
    }
}
