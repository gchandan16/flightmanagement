using AutoMapper;
using TicketService.Models;
using TicketService.DTO;
namespace TicketService.Mappings
{
    public class FlightProfile : Profile
    {
        public FlightProfile()
        {
            //Model to DTO
            CreateMap<Booking, BookingDto>();
            CreateMap<BookingDto, Booking>();
            CreateMap<Passenger, PassengerDto>();
            CreateMap<PassengerDto, Passenger>();
            CreateMap<Ticket, TicketDto>();
            CreateMap<TicketDto, Ticket>();
        }

    }
}
