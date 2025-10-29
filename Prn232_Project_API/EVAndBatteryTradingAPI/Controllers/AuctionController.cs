using Microsoft.AspNetCore.Mvc;

namespace EVAndBatteryTradingAPI.Controllers
{
    public class AuctionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
