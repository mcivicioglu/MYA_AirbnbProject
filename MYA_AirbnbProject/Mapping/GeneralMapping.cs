using AutoMapper;
using MYA_AirbnbProject.Dtos.AppUserDtos;
using MYA_AirbnbProject.Dtos.CategoryDtos;
using MYA_AirbnbProject.Dtos.CityDtos;
using MYA_AirbnbProject.Dtos.HouseDtos;
using MYA_AirbnbProject.Dtos.ReservationDtos;
using MYA_AirbnbProject.Dtos.ReviewDtos;
using MYA_AirbnbProject.Entities;

namespace MYA_AirbnbProject.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<AppUser, CreateAppUserDto>();
            CreateMap<AppUser, UpdateAppUserDto>();
            CreateMap<AppUser, ResultAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();

            CreateMap<Category, CreateCategoryDto>();
            CreateMap<Category, UpdateCategoryDto>();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<City, CreateCityDto>();
            CreateMap<City, UpdateCityDto>();
            CreateMap<City, ResultCityDto>().ReverseMap();
            CreateMap<City, GetByIdCityDto>().ReverseMap();

            CreateMap<House, CreateHouseDto>();
            CreateMap<House, UpdateHouseDto>();
            CreateMap<House, ResultHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();

            CreateMap<Reservation, CreateReservationDto>();
            CreateMap<Reservation, UpdateReservationDto>();
            CreateMap<Reservation, ResultReservationDto>().ReverseMap();
            CreateMap<Reservation, GetByIdReservationDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>();
            CreateMap<Review, UpdateReviewDto>();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();
        }
    }
}
