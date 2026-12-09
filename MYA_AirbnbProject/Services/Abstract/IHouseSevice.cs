using MYA_AirbnbProject.Dtos.HouseDtos;

namespace MYA_AirbnbProject.Services.Abstract
{
    public interface IHouseSevice
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task<GetByIdHouseDto> GetByIdHouseDtoAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);
        Task DeleteHouseAsync(string id);

    }
}
