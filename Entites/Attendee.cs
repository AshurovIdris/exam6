using System.ComponentModel.DataAnnotations;

public class Attendee
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; }=null!;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; }=null!;

    public DateTime RegisteredAt { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}