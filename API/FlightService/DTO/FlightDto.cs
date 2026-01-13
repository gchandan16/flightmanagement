using FlightService.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightService.DTO
{
    public class FlightDto
    {
        public int FlightId { get; set; }
        public int AirlineId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public int TotalSeats { get; set; }
        public decimal BasePrice { get; set; }
        public bool? IsActive { get; set; }
    }
}
