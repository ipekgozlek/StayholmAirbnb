using Microsoft.AspNetCore.Mvc;

namespace StayholmAirbnb.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutNavBarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
