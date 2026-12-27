using Microsoft.AspNetCore.Mvc;
using StayholmAirbnb.Dtos.AppUserDtos;
using StayholmAirbnb.Services.Abstract;

namespace StayholmAirbnb.Controllers
{
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AppUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }
        [HttpGet]
        public IActionResult CreateAppUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            await _appUserService.CreateAppUserAsync(createAppUserDto);
            TempData["Success"] = "Misafir eklendi.";
            return RedirectToAction("AppUserList");
        }
        public async Task<IActionResult> AppUserList()
        {
            var values = await _appUserService.GetAllAppUsersAsync();
            return View(values);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAppUser(string id)
        {
            await _appUserService.DeleteAppUserAsync(id);
            TempData["Success"] = "Misafir silindi.";
            return RedirectToAction("AppUserList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var value = await _appUserService.GetByIdAppUserAsync(id);
            if (value == null)
            {
                return NotFound();
            }
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            TempData["Success"] = "Misafir güncellendi.";
            return RedirectToAction("AppUserList");
        }




    }
}
