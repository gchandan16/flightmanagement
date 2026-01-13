using AutoMapper;
using FlightService.DTO;
using FlightService.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Services
{
    public class FlightServices : IFlightServices
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly IMapper _mapper;
        public FlightServices(FlightDbContext flightDbContext,IMapper mapper)
        {
             _flightDbContext = flightDbContext;
            _mapper = mapper;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="flight"></param>
        /// <returns></returns>
        public bool CreateFlight(FlightDto flight)
        {
            var entity = _mapper.Map<Flight>(flight);
            _flightDbContext.Add(entity);
            _flightDbContext.SaveChanges();
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool DeleteFlight(int id)
        {
            var flightsingle = _flightDbContext.Flights.Find(id);
            if (flightsingle != null)
            {
                _flightDbContext.Flights.Remove(flightsingle);
                _flightDbContext.SaveChanges(); return true;
            }
            else
            {
                return false;
            }
           
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<FlightDto> GetFlights()
        {
            var lstflights= _flightDbContext.Flights.ToList();
            return _mapper.Map<List<FlightDto>>(lstflights);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="flight"></param>
        /// <returns></returns>
        public bool UpdateFlight(int id, FlightDto flight)
        {
            var existingflight = _flightDbContext.Flights.Find(id);
            if (existingflight != null)
            {
                existingflight.FlightNumber=flight.FlightNumber;
                existingflight.TotalSeats=flight.TotalSeats;
                existingflight.BasePrice = flight.BasePrice;
                existingflight.IsActive = flight.IsActive;
                _flightDbContext.SaveChanges(); return true;
            }
            else
                _flightDbContext.SaveChanges(); return false;
        }
    }
}
