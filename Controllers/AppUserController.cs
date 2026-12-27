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
            TempData["SuccessMessage"] = "AppUser created successfully!";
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
            TempData["SuccessMessage"] = "AppUser deleted successfully!";
            return RedirectToAction("AppUserList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var value = await _appUserService.GetByIdAppUserAsync(id);
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            TempData["SuccessMessage"] = "AppUser updated successfully!";
            return RedirectToAction("AppUserList");
        }




    }
}
