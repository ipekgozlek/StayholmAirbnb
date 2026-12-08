using StayholmAirbnb.Dtos.ReviewDtos;

namespace StayholmAirbnb.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();

        Task CreateReviewAsync(CreateReviewDto createReviewDto);

        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);

        Task DeleteReviewAsync(string id);

        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
    }
}
