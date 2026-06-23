using Microsoft.EntityFrameworkCore;
using EventBookingAPI.Data;


public class TicketService : ITicketService
{
    private readonly ApplicationDbContext _context;

    public TicketService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> BuyTicketAsync(BuyTicketDto dto)
    {
        var exists = await _context.Tickets.AnyAsync(t =>
            t.EventId == dto.EventId &&
            t.AttendeeId == dto.AttendeeId);

        if (exists)
        {
            return "Ticket already purchased for this event";
        }

        var ticket = new Ticket
        {
            EventId = dto.EventId,
            AttendeeId = dto.AttendeeId,
            Price = dto.Price,
            PurchasedAt = DateTime.UtcNow
        };

        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();

        return "Ticket purchased successfully";
    }
}