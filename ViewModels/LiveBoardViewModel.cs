using ContestManager.Models;

namespace ContestManager.ViewModels;

// Data for the live schedule page.
public class LiveBoardViewModel
{
    public DateTime ServerNow { get; init; } = DateTime.Now;

    public IReadOnlyList<LiveBoardSlotRow> Slots { get; init; } = Array.Empty<LiveBoardSlotRow>();

    public string DayLabel { get; init; } = string.Empty;

    public DateTime SelectedDate { get; init; } = DateTime.Today;
}

public class LiveBoardSlotRow
{
    public int CompetitionSlotId { get; init; }

    public string Title { get; init; } = string.Empty;

    public string DivisionEvent { get; init; } = string.Empty;

    public string BoardLabel { get; init; } = string.Empty;

    public DateTime StartsAt { get; init; }

    public DateTime EndsAt { get; init; }

    // "Past", "Live", or "Upcoming" for CSS on the view.
    public string Phase { get; init; } = "Upcoming";
}
