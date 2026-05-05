using System.Diagnostics;
using ContestManager.Data;
using ContestManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContestManager.Controllers;

public class HomeController : Controller
{
    private readonly ContestDbContext _db;

    public HomeController(ContestDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Programming contest manager";

        var total = await _db.Contestants.CountAsync(cancellationToken);
        var checkedIn = await _db.Contestants.CountAsync(c => c.CheckedInStatus, cancellationToken);

        ViewBag.TotalContestants = total;
        ViewBag.CheckedIn = checkedIn;
        ViewBag.NotCheckedIn = total - checkedIn;

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
