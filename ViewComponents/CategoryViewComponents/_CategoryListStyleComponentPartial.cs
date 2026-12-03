using Microsoft.AspNetCore.Mvc;

namespace StayholmAirbnb.ViewComponents.CategoryViewComponents
{
    public class _CategoryListStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
