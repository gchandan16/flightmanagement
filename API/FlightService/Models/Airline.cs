using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Models;

[Table("airlines")]
[Index("AirlineCode", Name = "airlines_airline_code_key", IsUnique = true)]
public partial class Airline
{
    [Key]
    [Column("airline_id")]
    public int AirlineId { get; set; }

    [Column("airline_name")]
    [StringLength(100)]
    public string AirlineName { get; set; } = null!;

    [Column("airline_code")]
    [StringLength(10)]
    public string AirlineCode { get; set; } = null!;

    [InverseProperty("Airline")]
    public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
