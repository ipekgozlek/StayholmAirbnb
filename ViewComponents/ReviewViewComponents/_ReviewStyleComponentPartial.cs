using Microsoft.AspNetCore.Mvc;

namespace StayholmAirbnb.ViewComponents.ReviewViewComponents
{
    public class _ReviewStyleComponentPartial :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
