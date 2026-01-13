namespace TicketService.DTO
{
    public class TicketDto
    {
        public string TicketId { get; set; } = null!;
        public int BookingId { get; set; }
       public string? SeatNumber { get; set; }
        public decimal? PricePaid { get; set; }
        public DateTime? IssuedAt { get; set; }
    }
}
