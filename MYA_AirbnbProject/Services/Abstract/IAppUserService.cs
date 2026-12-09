using MYA_AirbnbProject.Dtos.AppUserDtos;

namespace MYA_AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);
        Task DeleteAppUserAsync(string id);
    }
}