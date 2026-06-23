using Microsoft.EntityFrameworkCore;
namespace EventBookingAPI.Data;


public class AttendeeService : IAttendeeService
{
    private readonly ApplicationDbContext _context;

    public AttendeeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AttendeeDto> CreateAsync(AttendeeCreateDto dto)
    {
        var attendee = new Attendee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            RegisteredAt = DateTime.UtcNow
        };

        await _context.Attendees.AddAsync(attendee);
        await _context.SaveChangesAsync();

        return new AttendeeDto
        {
            Id = attendee.Id,
            FullName = attendee.FullName,
            Email = attendee.Email
        };
    }

    public async Task<List<AttendeeDto>> GetAllAsync()
    {
        return await _context.Attendees
            .Select(a => new AttendeeDto
            {
                Id = a.Id,
                FullName = a.FullName,
                Email = a.Email
            })
            .ToListAsync();
    }
}