using AutoMapper;
using TicketService.DTO;
using TicketService.Models;

namespace TicketService.Services
{
    public class TicketServices : ITicketServices
    {
        private readonly TicketDbContext _ticketDbContext;
        private readonly IMapper _mapper;
        public TicketServices(TicketDbContext ticketDbContext, IMapper mapper)
        {
            _ticketDbContext=ticketDbContext;
            _mapper=mapper;
        }
        public bool CreateTicket(TicketDto ticket)
        {
            var entity = _mapper.Map<Ticket>(ticket);
            _ticketDbContext.Add(entity);
            _ticketDbContext.SaveChanges();
            return true;
        }

        public bool DeleteTicket(int id)
        {
            var ticketsingle = _ticketDbContext.Tickets.Find(id);
            if (ticketsingle != null)
            {
                _ticketDbContext.Tickets.Remove(ticketsingle);
                _ticketDbContext.SaveChanges(); return true;
            }
            return false;
        }

        public List<TicketDto> GetTicket()
        {
            var lstticket= _ticketDbContext.Tickets.ToList();
            return _mapper.Map<List<TicketDto>>(lstticket);
        }

        public bool UpdateTicket(int id, TicketDto ticket)
        {
            var existingTicket = _ticketDbContext.Tickets.Find(id);
            if (existingTicket != null)
            {
                existingTicket.PricePaid = 2000;
                _ticketDbContext.SaveChanges();return true;
            }
            return false;
        }
    }
}
