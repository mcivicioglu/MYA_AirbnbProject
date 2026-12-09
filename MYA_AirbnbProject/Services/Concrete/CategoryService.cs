using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_AirbnbProject.Dtos.CategoryDtos;
using MYA_AirbnbProject.Entities;
using MYA_AirbnbProject.Services.Abstract;
using MYA_AirbnbProject.Settings;

namespace MYA_AirbnbProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Category> _categoryCollection;
        public CategoryService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _mapper = mapper;
        }

        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var category = _mapper.Map<Category>(createCategoryDto);
            await _categoryCollection.InsertOneAsync(category);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            var result = await _categoryCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultCategoryDto>>(result);
        }

        public async Task<GetByIdCategoryDto> GetByIdCategoryDtosAsync(string id)
        {
            var category = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCategoryDto>(category);
        }

        public async Task UpdtaeCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            var category = await _categoryCollection.Find(x => x.CategoryId == updateCategoryDto.CategoryId).FirstOrDefaultAsync();

            if (category is null)
            {
                return;
            }
            _mapper.Map(updateCategoryDto, category);

            await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == updateCategoryDto.CategoryId, category);
        }
    }
}
