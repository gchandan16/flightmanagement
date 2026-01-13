using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TicketService.Models;

[Table("tickets")]
public partial class Ticket
{
    [Key]
    [Column("ticket_id")]
    [StringLength(20)]
    public string TicketId { get; set; } = null!;

    [Column("booking_id")]
    public int BookingId { get; set; }

    [Column("seat_number")]
    [StringLength(10)]
    public string? SeatNumber { get; set; }

    [Column("price_paid")]
    [Precision(10, 2)]
    public decimal? PricePaid { get; set; }

    [Column("issued_at", TypeName = "timestamp without time zone")]
    public DateTime? IssuedAt { get; set; }

    [ForeignKey("BookingId")]
    [InverseProperty("Tickets")]
    public virtual Booking Booking { get; set; } = null!;
}
