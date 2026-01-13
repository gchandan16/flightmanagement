using FlightService.DTO;
using FlightService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Controller
{
    [ApiController]
    [Route("api/[controller]")]

    public class FlightsController : ControllerBase
    {
        private readonly IFlightServices _flightService;
        public FlightsController(IFlightServices flightService)
        {
                _flightService = flightService;
        }
        [HttpGet]
        public IActionResult GetFlights()
        {
            return Ok("Flights working");
            //return Ok(_flightService.GetFlights());
        }

        [HttpPost]
        public IActionResult CreateFlight([FromBody] FlightDto flight)
        {
            //var result = _flightService.CreateFlight(flight);
            //return Ok(result);
             return Ok("CreateFlight working");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateFlight(int id, FlightDto flight)
        {
            //var existing = _flightService.UpdateFlight(id, flight);
            //return Ok(existing);
             return Ok("UpdateFlight working");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteFlight(int id)
        {
            //var result = _flightService.DeleteFlight(id);
            //return Ok(result);
             return Ok("DeleteFlight working");
        }
    }
}
