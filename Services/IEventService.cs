public interface IEventService
{
    Task<EventDto> CreateAsync(EventCreateDto dto);

    Task<List<EventDto>> GetAllAsync();

    Task<EventDetailsDto?> GetByIdAsync(int id);
}