using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Models;

[Table("routes")]
[Index("Source", "Destination", Name = "uq_route", IsUnique = true)]
public partial class Route
{
    [Key]
    [Column("route_id")]
    public int RouteId { get; set; }

    [Column("source")]
    [StringLength(100)]
    public string Source { get; set; } = null!;

    [Column("destination")]
    [StringLength(100)]
    public string Destination { get; set; } = null!;

    [Column("distance_km")]
    public int DistanceKm { get; set; }

    [InverseProperty("Route")]
    public virtual ICollection<FlightSchedule> FlightSchedules { get; set; } = new List<FlightSchedule>();
}
