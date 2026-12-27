using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using StayholmAirbnb.Dtos.AppUserDtos;
using StayholmAirbnb.Entities;
using StayholmAirbnb.Services.Abstract;
using StayholmAirbnb.Settings;


namespace StayholmAirbnb.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMapper _mapper;

        public AppUserService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            value.CreatedDate = DateTime.Now;
            await _appUserCollection.InsertOneAsync(value);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            await _appUserCollection.DeleteOneAsync(x => x.AppUserId == id);
        }

        public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            var values = await _appUserCollection.Find(_ => true).ToListAsync();
            return _mapper.Map<List<ResultAppUserDto>>(values);
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(value);
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {

            var update = Builders<AppUser>.Update
        .Set(x => x.Name, updateAppUserDto.Name)
        .Set(x => x.Surname, updateAppUserDto.Surname)
        .Set(x => x.Email, updateAppUserDto.Email)
        .Set(x => x.PhoneNumber, updateAppUserDto.PhoneNumber)
        .Set(x => x.Country, updateAppUserDto.Country)
        .Set(x => x.City, updateAppUserDto.City)
        .Set(x => x.ProfileImageUrl, updateAppUserDto.ProfileImageUrl)
        .Set(x => x.IsActive, updateAppUserDto.IsActive);

            await _appUserCollection.UpdateOneAsync(x => x.AppUserId == updateAppUserDto.AppUserId, update);
        }
    }
}

