using Microsoft.AspNetCore.Mvc;

namespace StayholmAirbnb.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult CategoryList()
        {
            return View();
        }
    }
}
