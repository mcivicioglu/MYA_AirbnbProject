using MYA_AirbnbProject.Dtos.CityDtos;

namespace MYA_AirbnbProject.Services.Abstract
{
    public interface ICityService
    {
        Task<List<ResultCityDto>> GetAllCitiesAsync();
        Task<GetByIdCityDto> GetByIdCityDtosAsync(string id);
        Task CreateCityAsync(CreateCityDto createCityDto);
        Task UpdtaeCityAsync(UpdateCityDto updateCityDto);
        Task DeleteCityAsync(string id);
    }
}
