using Microsoft.EntityFrameworkCore;
namespace EventBookingAPI.Data;

public class EventService : IEventService
{
    private readonly ApplicationDbContext _context;

    public EventService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventDto> CreateAsync(EventCreateDto dto)
    {
        var eventEntity = new Event
        {
            Title = dto.Title,
            Location = dto.Location,
            EventDate = dto.EventDate,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Events.AddAsync(eventEntity);
        await _context.SaveChangesAsync();

        return new EventDto
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title,
            Location = eventEntity.Location,
            EventDate = eventEntity.EventDate
        };
    }

    public async Task<List<EventDto>> GetAllAsync()
    {
        return await _context.Events
            .Select(e => new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Location = e.Location,
                EventDate = e.EventDate
            })
            .ToListAsync();
    }

    public async Task<EventDetailsDto?> GetByIdAsync(int id)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Tickets)
            .ThenInclude(t => t.Attendee)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (eventEntity == null)
            return null;

        return new EventDetailsDto
        {
            EventId = eventEntity.Id,
            Title = eventEntity.Title,
            Location = eventEntity.Location,
            EventDate = eventEntity.EventDate,
            Attendees = eventEntity.Tickets.Select(t => new AttendeeShortDto
            {
                Id = t.Attendee.Id,
                FullName = t.Attendee.FullName,
                Email = t.Attendee.Email
            }).ToList()
        };
    }
}