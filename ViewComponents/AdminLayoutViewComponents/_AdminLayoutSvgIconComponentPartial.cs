using Microsoft.AspNetCore.Mvc;

namespace StayholmAirbnb.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutSvgIconComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
