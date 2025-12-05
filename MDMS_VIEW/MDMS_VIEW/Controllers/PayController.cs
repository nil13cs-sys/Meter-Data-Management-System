using Microsoft.AspNetCore.Mvc;

namespace MDMS_VIEW.Controllers
{
    public class PayController : Controller
    {
        public IActionResult PayControllerView(string billingMonth, string consumerId, string meterSerialNo)
        {
            // Use the parameters to initialize your payment view
            ViewBag.BillingMonth = billingMonth;
            ViewBag.ConsumerId = consumerId;
            ViewBag.MeterSerialNo = meterSerialNo;

            return View();
        }
    }
}
