using TicketService.DTO;
using TicketService.Models;

namespace TicketService.Services
{
    public interface ITicketServices
    {
        public List<TicketDto> GetTicket();
        public bool CreateTicket(TicketDto ticket);
        public bool UpdateTicket(int id, TicketDto ticket);
        public bool DeleteTicket(int id);
    }
}
