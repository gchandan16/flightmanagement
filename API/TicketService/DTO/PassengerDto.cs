namespace TicketService.DTO
{
    public class PassengerDto
    {
        public int PassengerId { get; set; }
        public int BookingId { get; set; }
        public string FullName { get; set; } = null!;
        public int Age { get; set; }
        public string? Gender { get; set; }
    }
}
