using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TicketService.Models;

[Table("passengers")]
public partial class Passenger
{
    [Key]
    [Column("passenger_id")]
    public int PassengerId { get; set; }

    [Column("booking_id")]
    public int BookingId { get; set; }

    [Column("full_name")]
    [StringLength(150)]
    public string FullName { get; set; } = null!;

    [Column("age")]
    public int Age { get; set; }

    [Column("gender")]
    [StringLength(10)]
    public string? Gender { get; set; }

    [ForeignKey("BookingId")]
    [InverseProperty("Passengers")]
    public virtual Booking Booking { get; set; } = null!;
}
