using ContestManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ContestManager.Data;

// EF Core DbContext for this app.
public class ContestDbContext : DbContext
{
    public ContestDbContext(DbContextOptions<ContestDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contestant> Contestants => Set<Contestant>();

    public DbSet<CompetitionSlot> CompetitionSlots => Set<CompetitionSlot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contestant>()
            .HasIndex(c => c.DivisionEvent);

        modelBuilder.Entity<CompetitionSlot>()
            .HasIndex(s => s.StartsAt);

        // Demo contestants. IDs are fixed so the migration does not freak out.
        var seedTime = new DateTime(2026, 1, 15, 14, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<Contestant>().HasData(
            new Contestant
            {
                ContestantId = 1,
                FirstName = "Alex",
                LastName = "Rivera",
                School = "Northview High",
                Email = "alex.rivera@example.com",
                DivisionEvent = "Novice",
                CheckedInStatus = true,
                RegistrationDate = seedTime
            },
            new Contestant
            {
                ContestantId = 2,
                FirstName = "Jordan",
                LastName = "Lee",
                School = "Central Academy",
                Email = "jordan.lee@example.com",
                DivisionEvent = "Advanced",
                CheckedInStatus = false,
                RegistrationDate = seedTime.AddHours(1)
            },
            new Contestant
            {
                ContestantId = 3,
                FirstName = "Sam",
                LastName = "Nguyen",
                School = "Eastside STEM",
                Email = "sam.nguyen@example.com",
                DivisionEvent = "Novice",
                CheckedInStatus = false,
                RegistrationDate = seedTime.AddHours(2)
            });
    }
}
