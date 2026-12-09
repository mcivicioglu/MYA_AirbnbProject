using MYA_AirbnbProject.Dtos.ReservationDtos;

namespace MYA_AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
        Task<GetByIdReservationDto> GetByIdReservationAsync(string id);
        Task CreateReservationAsync(CreateReservationDto createReservationDto);
        Task UpdateReservationAsync(UpdateReservationDto updateReservationDto);
        Task DeleteReservationAsync(string id);
    }
}