using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using StayholmAirbnb.Dtos.AppUserDtos;
using StayholmAirbnb.Dtos.CategoryDtos;
using StayholmAirbnb.Entities;
using StayholmAirbnb.Services.Abstract;
using StayholmAirbnb.Settings;
using static MongoDB.Driver.WriteConcern;

namespace StayholmAirbnb.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appuser;
        private readonly IMapper _mapper;

        public AppUserService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appuser = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            await _appuser.InsertOneAsync(value);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            await _appuser.DeleteOneAsync(x => x.AppUserId == id);
        }

        public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            var values = await _appuser.Find(_ => true).ToListAsync();
            return _mapper.Map<List<ResultAppUserDto>>(values);
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            var value = await _appuser.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(value);
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            var value = _mapper.Map<AppUser>(updateAppUserDto);
            await _appuser.ReplaceOneAsync(x => x.AppUserId == value.AppUserId, value);
        }
        }
    }

