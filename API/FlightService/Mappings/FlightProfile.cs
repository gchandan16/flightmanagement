using AutoMapper;
using FlightService.Models;
using FlightService.DTO;

namespace FlightService.Mappings
{
    public class FlightProfile : Profile
    {
        public FlightProfile()
        {
            // Flight
            CreateMap<Flight, AirlineDto>();

            CreateMap<AirlineDto, Flight>();

            // Routes
            CreateMap<FlightService.Models.Route, RouteDto>().ReverseMap();

            // Airline
            CreateMap<Airline, AirlineDto>().ReverseMap();

            // Schedule
            CreateMap<FlightSchedule, FlightScheduleDto>();
            CreateMap<FlightScheduleDto, FlightSchedule>();
        }
     
    }
}
