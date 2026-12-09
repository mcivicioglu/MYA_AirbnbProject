using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_AirbnbProject.Dtos.ReviewDtos;
using MYA_AirbnbProject.Entities;
using MYA_AirbnbProject.Services.Abstract;
using MYA_AirbnbProject.Settings;

namespace MYA_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Review> _reviewCollection;

        public ReviewService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);

            _mapper = mapper;
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var review = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(review);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            return _mapper.Map<List<ResultReviewDto>>(reviews);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var review = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();

            return _mapper.Map<GetByIdReviewDto>(review);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var review = await _reviewCollection.Find(x => x.ReviewId == updateReviewDto.ReviewId).FirstOrDefaultAsync();

            if (review is null)
                return;

            _mapper.Map(updateReviewDto, review);

            await _reviewCollection.ReplaceOneAsync(x => x.ReviewId == updateReviewDto.ReviewId, review);
        }
    }
}