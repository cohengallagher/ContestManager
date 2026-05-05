using ContestManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ContestManager.Data;

// Runs at startup: migrate DB, add fake schedule rows for today if there are none.
public static class DbInitializer
{
    public static async Task InitializeAsync(ContestDbContext db, ILogger logger, CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);

        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var hasToday = await db.CompetitionSlots
            .AnyAsync(s => s.StartsAt < tomorrow && s.EndsAt > today, cancellationToken);

        if (hasToday)
        {
            return;
        }

        logger.LogInformation("Seeding demo competition slots for {Date}", today);

        var start = today.AddHours(9);
        var blocks = new List<CompetitionSlot>
        {
            new()
            {
                Title = "Check in and seating",
                DivisionEvent = "All divisions",
                BoardLabel = "Main hall",
                StartsAt = start,
                EndsAt = start.AddMinutes(45),
                DisplayOrder = 1
            },
            new()
            {
                Title = "Novice practice round",
                DivisionEvent = "Novice",
                BoardLabel = "Board A",
                StartsAt = start.AddMinutes(45),
                EndsAt = start.AddMinutes(105),
                DisplayOrder = 2
            },
            new()
            {
                Title = "Advanced main round",
                DivisionEvent = "Advanced",
                BoardLabel = "Board B",
                StartsAt = start.AddMinutes(105),
                EndsAt = start.AddMinutes(165),
                DisplayOrder = 3
            },
            new()
            {
                Title = "Novice main round",
                DivisionEvent = "Novice",
                BoardLabel = "Board A",
                StartsAt = start.AddMinutes(165),
                EndsAt = start.AddMinutes(225),
                DisplayOrder = 4
            },
            new()
            {
                Title = "Awards and wrap up",
                DivisionEvent = "All divisions",
                BoardLabel = "Main hall",
                StartsAt = start.AddMinutes(225),
                EndsAt = start.AddMinutes(285),
                DisplayOrder = 5
            }
        };

        db.CompetitionSlots.AddRange(blocks);
        await db.SaveChangesAsync(cancellationToken);
    }
}
