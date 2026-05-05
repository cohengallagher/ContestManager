using ContestManager.Data;
using ContestManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContestManager.Controllers;

public class ReportsController : Controller
{
    private readonly ContestDbContext _db;

    public ReportsController(ContestDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.PageTitle = "Summary report";
        ViewData["GeneratedAt"] = DateTime.Now;

        var all = await _db.Contestants.AsNoTracking().ToListAsync();

        var byDivision = all
            .GroupBy(c => c.DivisionEvent)
            .OrderBy(g => g.Key)
            .Select(g => new DivisionCountRow
            {
                DivisionEvent = g.Key,
                Total = g.Count(),
                CheckedIn = g.Count(c => c.CheckedInStatus)
            })
            .ToList();

        var vm = new ReportViewModel
        {
            TotalContestants = all.Count,
            CheckedInCount = all.Count(c => c.CheckedInStatus),
            NotCheckedInCount = all.Count(c => !c.CheckedInStatus),
            ByDivision = byDivision,
            NotCheckedInList = all
                .Where(c => !c.CheckedInStatus)
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToList()
        };

        return View(vm);
    }
}
