public interface IAttendeeService
{
    Task<AttendeeDto> CreateAsync(AttendeeCreateDto dto);

    Task<List<AttendeeDto>> GetAllAsync();
}