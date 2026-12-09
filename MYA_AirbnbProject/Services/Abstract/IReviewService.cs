using MYA_AirbnbProject.Dtos.ReviewDtos;

namespace MYA_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
    }
}