using FlightService.DTO;
using FlightService.Models;

namespace FlightService.Services
{
    public interface IFlightServices
    {
        public List<FlightDto>  GetFlights();
        public bool CreateFlight(FlightDto flight);
        public bool UpdateFlight(int id, FlightDto flight);
        public bool DeleteFlight(int id);
    }
}
