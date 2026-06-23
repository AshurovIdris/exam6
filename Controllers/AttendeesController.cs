using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventBookingAPI.Data;

[ApiController]
[Route("attendees")]
public class AttendeesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public AttendeesController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<AttendeeDto>> Create(AttendeeCreateDto dto)
    {
        var attendee = _mapper.Map<Attendee>(dto);

        attendee.RegisteredAt = DateTime.UtcNow;

        _context.Attendees.Add(attendee);

        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<AttendeeDto>(attendee));
    }

    [HttpGet]
    public async Task<ActionResult<List<AttendeeDto>>> GetAll()
    {
        var attendees = await _context.Attendees.ToListAsync();

        return Ok(_mapper.Map<List<AttendeeDto>>(attendees));
    }
}