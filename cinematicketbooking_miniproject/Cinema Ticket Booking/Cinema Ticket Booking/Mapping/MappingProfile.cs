using AutoMapper;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.DTOs;

namespace Cinema_Ticket_Booking.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Movie, MovieDTOV1>();
            CreateMap<Movie, MovieDTOV2>();

            CreateMap<Auditorium, AuditoriumDTO>();

            CreateMap<Customer, CustomerDTO>();

            CreateMap<ShowTime, ShowTimeDTO>()
                .ForMember(dest => dest.MovieName, opt => opt.MapFrom(src => src.Movie.Name))
                .ForMember(dest => dest.AuditoriumRoomNumber, opt => opt.MapFrom(src => src.Auditorium.RoomNumber));

            CreateMap<Booking, BookingDTO>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Name))
                .ForMember(dest => dest.CustomerEmail, opt => opt.MapFrom(src => src.Customer.Email))
                .ForMember(dest => dest.ShowTiming, opt => opt.MapFrom(src => src.ShowTime.ShowTiming))
                .ForMember(dest => dest.MovieName, opt => opt.MapFrom(src => src.ShowTime.Movie.Name))
                .ForMember(dest => dest.AuditoriumRoomNumber, opt => opt.MapFrom(src => src.ShowTime.Auditorium.RoomNumber));
        }
    }
}