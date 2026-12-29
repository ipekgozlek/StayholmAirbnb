using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using StayholmAirbnb.Dtos.HouseDtos;
using StayholmAirbnb.Entities;
using StayholmAirbnb.Services.Abstract;
using StayholmAirbnb.Settings;

namespace StayholmAirbnb.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;

        public HouseService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var houses = await _houseCollection.Find(_ => true).ToListAsync();

            var categoryIds = houses
                .Select(h => h.CategoryId)
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .ToList();
            var categories = await _categoryCollection
                .Find(c => categoryIds.Contains(c.CategoryId)).ToListAsync();
            var categoryNames = categories.ToDictionary(c => c.CategoryId, c => c.CategoryName);
            var result = _mapper.Map<List<ResultHouseDto>>(houses);
            foreach (var house in result)
            {
                if (house.CategoryId != null && categoryNames.TryGetValue(house.CategoryId, out var categoryName))
                {
                    house.CategoryName = categoryName;
                }
                else
                {
                    house.CategoryName = "Kategorisiz";
                }
            }
            return result;
        }
        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var house = _mapper.Map<House>(createHouseDto);
            house.ImageUrls = (createHouseDto.ImageUrls ?? new List<string>()).Where(url => !string.IsNullOrWhiteSpace(url)).ToList();
            house.Amenities = createHouseDto.Amenities ?? new List<string>();
            house.Rating = 0;
            house.ReviewCount = 0;
            house.CreatedDate = DateTime.Now;

            await _houseCollection.InsertOneAsync(house);
        }
        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        }
        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);
        }
        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            var value = _mapper.Map<House>(updateHouseDto);
            await _houseCollection.FindOneAndReplaceAsync(x => x.HouseId == value.HouseId, value);
        }

    }
}
