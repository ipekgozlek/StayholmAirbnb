using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using StayholmAirbnb.Dtos.ReviewDtos;
using StayholmAirbnb.Entities;
using StayholmAirbnb.Services.Abstract;
using StayholmAirbnb.Settings;

namespace StayholmAirbnb.Services.Concrete
{
    
        public class ReviewService : IReviewService
        {
            private readonly IMongoCollection<Review> _reviewCollection;
            private readonly IMapper _mapper;

            public ReviewService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
            {
                var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
                var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
                _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
                _mapper = mapper;
            }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }
        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }
    }
    
}
