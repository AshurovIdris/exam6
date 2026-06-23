using AutoMapper;
namespace EventBookingAPI.Profiles;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Event, EventDto>();
        CreateMap<EventCreateDto, Event>();

        CreateMap<Attendee, AttendeeDto>();
        CreateMap<AttendeeCreateDto, Attendee>();
    }
}