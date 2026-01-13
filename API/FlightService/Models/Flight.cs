using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Models;

[Table("flights")]
[Index("FlightNumber", Name = "flights_flight_number_key", IsUnique = true)]
public partial class Flight
{
    [Key]
    [Column("flight_id")]
    public int FlightId { get; set; }

    [Column("airline_id")]
    public int AirlineId { get; set; }

    [Column("flight_number")]
    [StringLength(20)]
    public string FlightNumber { get; set; } = null!;

    [Column("total_seats")]
    public int TotalSeats { get; set; }

    [Column("base_price")]
    [Precision(10, 2)]
    public decimal BasePrice { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }

    [ForeignKey("AirlineId")]
    [InverseProperty("Flights")]
    public virtual Airline Airline { get; set; } = null!;

    [InverseProperty("Flight")]
    public virtual ICollection<FlightSchedule> FlightSchedules { get; set; } = new List<FlightSchedule>();
}
