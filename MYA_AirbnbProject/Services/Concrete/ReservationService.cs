using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYA_AirbnbProject.Dtos.ReservationDtos;
using MYA_AirbnbProject.Entities;
using MYA_AirbnbProject.Services.Abstract;
using MYA_AirbnbProject.Settings;

namespace MYA_AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Reservation> _reservationCollection;

        public ReservationService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(
                mongoDbSettings.Value.ReservationCollectionName);
            _mapper = mapper;
        }

        public async Task CreateReservationAsync(
            CreateReservationDto createReservationDto)
        {
            var reservation = _mapper.Map<Reservation>(createReservationDto);
            await _reservationCollection.InsertOneAsync(reservation);
        }

        public async Task DeleteReservationAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(x => x.ReservationId == id);
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var reservations = await _reservationCollection.Find(x => true).ToListAsync();

            return _mapper.Map<List<ResultReservationDto>>(reservations);
        }

        public async Task<GetByIdReservationDto> GetByIdReservationAsync(string id)
        {
            var reservation = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();

            return _mapper.Map<GetByIdReservationDto>(reservation);
        }

        public async Task UpdateReservationAsync(
            UpdateReservationDto updateReservationDto)
        {
            var reservation = await _reservationCollection.Find(x => x.ReservationId == updateReservationDto.ReservationId).FirstOrDefaultAsync();
            if (reservation is null)
                return;

            _mapper.Map(updateReservationDto, reservation);

            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == updateReservationDto.ReservationId, reservation);
        }
    }
}