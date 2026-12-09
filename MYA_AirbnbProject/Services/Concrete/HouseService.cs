using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_AirbnbProject.Dtos.HouseDtos;
using MYA_AirbnbProject.Entities;
using MYA_AirbnbProject.Services.Abstract;
using MYA_AirbnbProject.Settings;

namespace MYA_AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseSevice
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<House> _houseCollection;
        public HouseService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
        }
        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var house = _mapper.Map<House>(createHouseDto);
            await _houseCollection.InsertOneAsync(house);
        }

        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var result = await _houseCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(result);
        }

        public async Task<GetByIdHouseDto> GetByIdHouseDtoAsync(string id)
        {
            var house = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(house);
        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            var house = await _houseCollection.Find(x => x.HouseId == updateHouseDto.HouseId).FirstOrDefaultAsync();

            if (house is null)
            {
                return;
            }

            _mapper.Map(updateHouseDto, house);

            await _houseCollection.ReplaceOneAsync(x => x.HouseId == updateHouseDto.HouseId, house);
        }
    }
}
