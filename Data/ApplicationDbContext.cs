using Microsoft.EntityFrameworkCore;
namespace EventBookingAPI.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Event> Events { get; set; }

    public DbSet<Attendee> Attendees { get; set; }

    public DbSet<Ticket> Tickets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Event)
            .WithMany(e => e.Tickets)
            .HasForeignKey(t => t.EventId);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Attendee)
            .WithMany(a => a.Tickets)
            .HasForeignKey(t => t.AttendeeId);

        modelBuilder.Entity<Ticket>()
            .HasIndex(t => new { t.EventId, t.AttendeeId })
            .IsUnique();

        modelBuilder.Entity<Ticket>()
            .Property(t => t.Price)
            .HasColumnType("decimal(10,2)");
    }
}