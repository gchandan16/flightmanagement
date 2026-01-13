namespace TicketService.DTO
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int ScheduleId { get; set; }
        public string BookingStatus { get; set; } = null!;
        public DateTime? BookedAt { get; set; }
    }
}
