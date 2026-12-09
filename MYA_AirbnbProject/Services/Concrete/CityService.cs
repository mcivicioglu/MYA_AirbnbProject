using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_AirbnbProject.Dtos.CityDtos;
using MYA_AirbnbProject.Entities;
using MYA_AirbnbProject.Services.Abstract;
using MYA_AirbnbProject.Settings;

namespace MYA_AirbnbProject.Services.Concrete
{
    public class CityService : ICityService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<City> _cityCollection;
        public CityService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _cityCollection = mongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName);
            _mapper = mapper;
        }

        public async Task CreateCityAsync(CreateCityDto createCityDto)
        {
            var city = _mapper.Map<City>(createCityDto);
            await _cityCollection.InsertOneAsync(city);
        }

        public async Task DeleteCityAsync(string id)
        {
            await _cityCollection.DeleteOneAsync(x => x.CityId == id);
        }

        public async Task<List<ResultCityDto>> GetAllCitiesAsync()
        {
            var result = await _cityCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultCityDto>>(result);
        }

        public async Task<GetByIdCityDto> GetByIdCityDtosAsync(string id)
        {
            var city = await _cityCollection.Find(x => x.CityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCityDto>(city);
        }

        public async Task UpdtaeCityAsync(UpdateCityDto updateCityDto)
        {
            var city = await _cityCollection.Find(x => x.CityId == updateCityDto.CityId).FirstOrDefaultAsync();

            if (city is null)
            {
                return;
            }
            _mapper.Map(updateCityDto, city);

            await _cityCollection.ReplaceOneAsync(x => x.CityId == updateCityDto.CityId, city);
        }
    }
}
