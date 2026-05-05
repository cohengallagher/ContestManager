using ContestManager.Models;

namespace ContestManager.ViewModels;

// Numbers for the report page.
public class ReportViewModel
{
    public int TotalContestants { get; init; }

    public int CheckedInCount { get; init; }

    public int NotCheckedInCount { get; init; }

    public IReadOnlyList<DivisionCountRow> ByDivision { get; init; } = Array.Empty<DivisionCountRow>();

    public IReadOnlyList<Contestant> NotCheckedInList { get; init; } = Array.Empty<Contestant>();
}

public class DivisionCountRow
{
    public string DivisionEvent { get; init; } = string.Empty;

    public int Total { get; init; }

    public int CheckedIn { get; init; }
}
