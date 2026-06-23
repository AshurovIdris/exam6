using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventBookingAPI.Data;

[ApiController]
[Route("tickets")]
public class TicketsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TicketsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("buy")]
    public async Task<IActionResult> Buy(BuyTicketDto dto)
    {
        bool exists = await _context.Tickets.AnyAsync(x =>
            x.EventId == dto.EventId &&
            x.AttendeeId == dto.AttendeeId);

        if (exists)
        {
            return BadRequest("Ticket already purchased.");
        }

        var ticket = new Ticket
        {
            EventId = dto.EventId,
            AttendeeId = dto.AttendeeId,
            Price = dto.Price,
            PurchasedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        return Ok(ticket.Id);
    }
}