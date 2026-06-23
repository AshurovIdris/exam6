using System.ComponentModel.DataAnnotations;

public class Event
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; }=null!;

    [Required]
    [MaxLength(100)]
    public string Location { get; set; }=null!;

    public DateTime EventDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}