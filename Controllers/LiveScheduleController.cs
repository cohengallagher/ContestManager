using ContestManager.Data;
using ContestManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContestManager.Controllers;

// Attribute routing example: /competition/live-board
[Route("competition")]
public class LiveScheduleController : Controller
{
    private readonly ContestDbContext _db;

    public LiveScheduleController(ContestDbContext db)
    {
        _db = db;
    }

    [HttpGet("live-board")]
    public async Task<IActionResult> LiveBoard([FromQuery] DateTime? day)
    {
        var targetDay = (day ?? DateTime.Today).Date;
        var nextDay = targetDay.AddDays(1);

        var slots = await _db.CompetitionSlots
            .AsNoTracking()
            .Where(s => s.StartsAt >= targetDay && s.StartsAt < nextDay)
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.StartsAt)
            .ToListAsync();

        var now = DateTime.Now;

        var rows = slots.Select(s =>
        {
            string phase;
            if (now < s.StartsAt)
            {
                phase = "Upcoming";
            }
            else if (now <= s.EndsAt)
            {
                phase = "Live";
            }
            else
            {
                phase = "Past";
            }

            return new LiveBoardSlotRow
            {
                CompetitionSlotId = s.CompetitionSlotId,
                Title = s.Title,
                DivisionEvent = s.DivisionEvent,
                BoardLabel = s.BoardLabel,
                StartsAt = s.StartsAt,
                EndsAt = s.EndsAt,
                Phase = phase
            };
        }).ToList();

        var vm = new LiveBoardViewModel
        {
            ServerNow = now,
            Slots = rows,
            DayLabel = targetDay.ToString("dddd, MMMM d, yyyy"),
            SelectedDate = targetDay
        };

        ViewBag.PageTitle = "Live competition board";
        return View(vm);
    }
}
