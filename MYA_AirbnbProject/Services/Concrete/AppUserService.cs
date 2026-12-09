using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_AirbnbProject.Dtos.AppUserDtos;
using MYA_AirbnbProject.Entities;
using MYA_AirbnbProject.Services.Abstract;
using MYA_AirbnbProject.Settings;

namespace MYA_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<AppUser> _appUserCollection;

        public AppUserService(
            IOptions<MongoDbSettings> mongoDbSettings,
            IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);

            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var appUser = _mapper.Map<AppUser>(createAppUserDto);
            await _appUserCollection.InsertOneAsync(appUser);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            await _appUserCollection.DeleteOneAsync(x => x.AppUserId == id);
        }

        public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            var appUsers = await _appUserCollection.Find(x => true).ToListAsync();

            return _mapper.Map<List<ResultAppUserDto>>(appUsers);
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            var appUser = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();

            return _mapper.Map<GetByIdAppUserDto>(appUser);
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            var appUser = await _appUserCollection.Find(x => x.AppUserId == updateAppUserDto.AppUserId).FirstOrDefaultAsync();

            if (appUser is null)
                return;

            _mapper.Map(updateAppUserDto, appUser);

            await _appUserCollection.ReplaceOneAsync(x => x.AppUserId == updateAppUserDto.AppUserId, appUser);
        }
    }
}