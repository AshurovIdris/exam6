using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventBookingAPI.Data;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

public EventsController(IEventService eventService)
{
    _eventService = eventService;
}
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public EventsController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(EventCreateDto dto)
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

        var result = new EventDto
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title,
            Location = eventEntity.Location,
            EventDate = eventEntity.EventDate
        };

        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<List<EventDto>>> GetAll()
    {
        var events = await _context.Events.ToListAsync();

        var result = _mapper.Map<List<EventDto>>(events);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EventDetailsDto>> GetById(int id)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Tickets)
            .ThenInclude(t => t.Attendee)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (eventEntity == null)
            return NotFound();

        var result = new EventDetailsDto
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

        return Ok(result);
    }
}