using Microsoft.AspNetCore.Mvc;
using StayholmAirbnb.Dtos.ReviewDtos;
using StayholmAirbnb.Services.Abstract;

namespace StayholmAirbnb.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IActionResult ReviewList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateReview()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }
    }
}
