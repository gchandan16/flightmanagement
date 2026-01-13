using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Models;

[Table("flight_schedules")]
public partial class FlightSchedule
{
    [Key]
    [Column("schedule_id")]
    public int ScheduleId { get; set; }

    [Column("flight_id")]
    public int FlightId { get; set; }

    [Column("route_id")]
    public int RouteId { get; set; }

    [Column("departure_time", TypeName = "timestamp without time zone")]
    public DateTime DepartureTime { get; set; }

    [Column("arrival_time", TypeName = "timestamp without time zone")]
    public DateTime ArrivalTime { get; set; }

    [Column("available_seats")]
    public int AvailableSeats { get; set; }

    [ForeignKey("FlightId")]
    [InverseProperty("FlightSchedules")]
    public virtual Flight Flight { get; set; } = null!;

    [ForeignKey("RouteId")]
    [InverseProperty("FlightSchedules")]
    public virtual Route Route { get; set; } = null!;
}
