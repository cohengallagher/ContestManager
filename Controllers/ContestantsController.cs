using ContestManager.Data;
using ContestManager.Models;
using ContestManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContestManager.Controllers;

// CRUD for contestants, plus list filters and check in.
public class ContestantsController : Controller
{
    private const string SortCookieName = "contest_sort_order";

    private const string DivisionCookieName = "contest_division_filter";

    private const string DivisionSessionKey = "contest_division_session";

    private readonly ContestDbContext _db;

    private readonly ILogger<ContestantsController> _logger;

    public ContestantsController(ContestDbContext db, ILogger<ContestantsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? search, string? division, string? sort)
    {
        ViewBag.ListHeading = "Contestants";
        ViewData["HelpText"] = "Use search and division filters together to narrow the list quickly.";

        var sortKey = string.IsNullOrWhiteSpace(sort) ? Request.Cookies[SortCookieName] : sort;
        if (string.IsNullOrWhiteSpace(sortKey))
        {
            sortKey = "name";
        }

        if (!string.IsNullOrWhiteSpace(sort))
        {
            Response.Cookies.Append(SortCookieName, sortKey, new CookieOptions
            {
                IsEssential = true,
                HttpOnly = false,
                MaxAge = TimeSpan.FromDays(60),
                SameSite = SameSiteMode.Lax
            });
        }

        string? divisionFilter = null;
        if (Request.Query.ContainsKey("division"))
        {
            if (string.IsNullOrWhiteSpace(division))
            {
                HttpContext.Session.Remove(DivisionSessionKey);
                Response.Cookies.Delete(DivisionCookieName);
                divisionFilter = null;
            }
            else
            {
                HttpContext.Session.SetString(DivisionSessionKey, division);
                Response.Cookies.Append(DivisionCookieName, division, new CookieOptions
                {
                    IsEssential = true,
                    HttpOnly = false,
                    MaxAge = TimeSpan.FromDays(60),
                    SameSite = SameSiteMode.Lax
                });

                divisionFilter = division;
            }
        }
        else
        {
            divisionFilter = HttpContext.Session.GetString(DivisionSessionKey);
            if (string.IsNullOrWhiteSpace(divisionFilter))
            {
                divisionFilter = Request.Cookies[DivisionCookieName];
            }
        }

        var query = _db.Contestants.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.FirstName.Contains(term) ||
                c.LastName.Contains(term) ||
                c.School.Contains(term) ||
                c.Email.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(divisionFilter))
        {
            query = query.Where(c => c.DivisionEvent == divisionFilter);
        }

        query = sortKey switch
        {
            "date" => query.OrderByDescending(c => c.RegistrationDate),
            "division" => query.OrderBy(c => c.DivisionEvent).ThenBy(c => c.LastName),
            _ => query.OrderBy(c => c.LastName).ThenBy(c => c.FirstName)
        };

        var list = await query.ToListAsync();

        var divisions = await _db.Contestants
            .AsNoTracking()
            .Select(c => c.DivisionEvent)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();

        var vm = new ContestantListViewModel
        {
            Contestants = list,
            Search = search,
            DivisionFilter = divisionFilter,
            SortKey = sortKey,
            DivisionOptions = divisions
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var contestant = await _db.Contestants.AsNoTracking().FirstOrDefaultAsync(c => c.ContestantId == id);
        if (contestant == null)
        {
            return NotFound();
        }

        ViewBag.PageTitle = $"Details for {contestant.FullName}";
        return View(contestant);
    }

    public IActionResult Create()
    {
        ViewBag.PageTitle = "Add contestant";
        return View(new Contestant());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Contestant model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.PageTitle = "Add contestant";
            return View(model);
        }

        model.RegistrationDate = DateTime.UtcNow;
        _db.Contestants.Add(model);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "The contestant was created successfully.";
        _logger.LogInformation("Created contestant {Id}", model.ContestantId);
        return RedirectToAction(nameof(Details), new { id = model.ContestantId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var contestant = await _db.Contestants.FindAsync(id);
        if (contestant == null)
        {
            return NotFound();
        }

        ViewBag.PageTitle = "Edit contestant";
        return View(contestant);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Contestant model)
    {
        if (id != model.ContestantId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.PageTitle = "Edit contestant";
            return View(model);
        }

        var existing = await _db.Contestants.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.FirstName = model.FirstName;
        existing.LastName = model.LastName;
        existing.School = model.School;
        existing.Email = model.Email;
        existing.DivisionEvent = model.DivisionEvent;
        existing.CheckedInStatus = model.CheckedInStatus;

        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "The contestant was updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var contestant = await _db.Contestants.AsNoTracking().FirstOrDefaultAsync(c => c.ContestantId == id);
        if (contestant == null)
        {
            return NotFound();
        }

        return View(contestant);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var existing = await _db.Contestants.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        _db.Contestants.Remove(existing);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "The contestant was removed.";
        return RedirectToAction(nameof(Index));
    }

    // Also mapped as /contest/checkin/{id} in Program.cs
    [HttpGet]
    public async Task<IActionResult> CheckIn(int id)
    {
        var existing = await _db.Contestants.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.CheckedInStatus = true;
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "Check in completed.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
