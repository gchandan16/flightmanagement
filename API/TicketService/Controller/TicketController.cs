using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketService.DTO;
using TicketService.Services;

namespace TicketService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketServices _ticketService;
        public TicketController(ITicketServices ticketService)
        {
            _ticketService = ticketService;
        }
        [HttpGet]
        public IActionResult GetTicket()
        {
             //return Ok("Ticket working");
             return Ok(_ticketService.GetTicket());
        }

        [HttpPost]
        public IActionResult CreateTicket([FromBody] TicketDto ticket)
        {
            var result = _ticketService.CreateTicket(ticket);
            return Ok(result);
            //return Ok("CreateTicket working");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTicket(int id, TicketDto ticket)
        {
            var existing = _ticketService.UpdateTicket(id, ticket);
            return Ok(existing);
            //return Ok("UpdateTicket working");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTicket(int id)
        {
            var result = _ticketService.DeleteTicket(id);
            return Ok(result);
            // return Ok("DeleteTicket working");
        }
    }
}
