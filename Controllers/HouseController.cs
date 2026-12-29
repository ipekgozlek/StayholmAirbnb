using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StayholmAirbnb.Dtos.HouseDtos;
using StayholmAirbnb.Services.Abstract;

namespace StayholmAirbnb.Controllers
{
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;

        public HouseController(IHouseService houseService, ICategoryService categoryService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            await _houseService.CreateHouseAsync(createHouseDto);
            TempData["Success"] = "İlan eklendi.";
            return RedirectToAction("HouseList");
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            ViewBag.Categories = categories.Where(c => c.IsActive).Select(c => new SelectListItem
            {
                Text = c.CategoryName,
                Value = c.CategoryId
            }).ToList();
        }
    }
}