using StayholmAirbnb.Dtos.AppUserDtos;
using StayholmAirbnb.Services.Abstract;

namespace StayholmAirbnb.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        public Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAppUserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            throw new NotImplementedException();
        }
    }
}
