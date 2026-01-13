using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightService.DTO
{
    public class RouteDto
    {
        public int RouteId { get; set; }
        public string Source { get; set; } = null!;
        public string Destination { get; set; } = null!;
        public int DistanceKm { get; set; }
    }
}
