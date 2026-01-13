using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TicketService.Models;

[Table("bookings")]
public partial class Booking
{
    [Key]
    [Column("booking_id")]
    public int BookingId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("schedule_id")]
    public int ScheduleId { get; set; }

    [Column("booking_status")]
    [StringLength(20)]
    public string BookingStatus { get; set; } = null!;

    [Column("booked_at", TypeName = "timestamp without time zone")]
    public DateTime? BookedAt { get; set; }

    [InverseProperty("Booking")]
    public virtual ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();

    [InverseProperty("Booking")]
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
