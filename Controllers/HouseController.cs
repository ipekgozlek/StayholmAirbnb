using Microsoft.AspNetCore.Mvc;
using StayholmAirbnb.Services.Abstract;

namespace StayholmAirbnb.Controllers
{
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;

        public HouseController(IHouseService houseService)
        {
            _houseService = houseService;
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesAsync();
            return View(values);
        }
    }
}