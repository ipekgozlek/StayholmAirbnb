using StayholmAirbnb.Dtos.AppUserDtos;

namespace StayholmAirbnb.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);
        Task DeleteAppUserAsync(string id);
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
    }
}
