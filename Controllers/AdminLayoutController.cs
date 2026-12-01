using Microsoft.AspNetCore.Mvc;

namespace StayholmAirbnb.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
