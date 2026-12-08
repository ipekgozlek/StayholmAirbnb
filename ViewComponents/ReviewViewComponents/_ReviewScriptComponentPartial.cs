using Microsoft.AspNetCore.Mvc;

namespace StayholmAirbnb.ViewComponents.ReviewViewComponents
{
    public class _ReviewScriptComponentPartial :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
