public class EventDetailsDto
{
    public int EventId { get; set; }
    public string Title { get; set; }
    public string Location { get; set; }
    public DateTime EventDate { get; set; }

    public List<AttendeeShortDto> Attendees { get; set; }
}