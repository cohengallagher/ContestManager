using ContestManager.Models;

namespace ContestManager.ViewModels;

// Stuff the contestant list page needs in one object.
public class ContestantListViewModel
{
    public IReadOnlyList<Contestant> Contestants { get; init; } = Array.Empty<Contestant>();

    public string? Search { get; init; }

    public string? DivisionFilter { get; init; }

    public string SortKey { get; init; } = "name";

    public IReadOnlyList<string> DivisionOptions { get; init; } = Array.Empty<string>();
}
