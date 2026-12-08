using Microsoft.AspNetCore.Mvc;
using StayholmAirbnb.Services.Abstract;

namespace StayholmAirbnb.ViewComponents.ReviewViewComponents
{
    public class _ReviewListComponentPartial:ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewListComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _reviewService.GetAllReviewsAsync();
            return View(value);
        }
    }
}
