using TA_sem3.Data;
using TA_sem3.Models;
using TA_sem3.Services.Filters;
using TA_sem3.Services.Generic;
using TA_sem3.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

public class DestinationsController : Controller
{
    private const int PageSize = 9;

    private readonly ApplicationDbContext _db;
    private readonly IDestinationAction _action;
    private readonly DestinationFilterDictionary _filters;
    private readonly UserManager<IdentityUser> _users;

    public DestinationsController(ApplicationDbContext db, IDestinationAction action, DestinationFilterDictionary filters, UserManager<IdentityUser> users)
    {
        _db = db;
        _action = action;
        _filters = filters;
        _users = users;
    }

    // Katalog: pencarian nama + filter wilayah & kategori + pagination
    public async Task<IActionResult> Index(string? q, string? region, string? category, int page = 1)
    {
        var active = await _db.Destinations.AsNoTracking()
            .Include(d => d.DestinationCategories).ThenInclude(dc => dc.Category)
            .Include(d => d.Reviews)
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .ToListAsync();

        var result = _action.Search(active, q);
        result = _filters.Apply(result, new Dictionary<string, string?>
        {
            ["region"] = region,
            ["category"] = category
        });

        var paged = new GenericCollectionService<Destination>(result).GetPage(page, PageSize);

        ViewBag.Regions = active.Select(d => d.Region).Distinct().OrderBy(r => r).ToList();
        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync();

        return View(paged);
    }

    public async Task<IActionResult> Details(int id)
    {
        var d = await _db.Destinations.AsNoTracking()
            .Include(x => x.DestinationCategories).ThenInclude(dc => dc.Category)
            .Include(x => x.DestinationFacilities).ThenInclude(df => df.Facility)
            .Include(x => x.Reviews).ThenInclude(r => r.User)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.DestinationId == id);

        // Destinasi nonaktif hanya boleh dilihat Admin
        if (d == null || (!d.IsActive && !User.IsInRole("Admin"))) return NotFound();

        var userId = _users.GetUserId(User);
        var today = DateTime.Today;

        ViewBag.Trips = await _db.Trips.AsNoTracking()
            .Include(t => t.Participants)
            .Where(t => t.DestinationId == id && t.Status == TripStatus.Dibuka && t.StartDate >= today)
            .OrderBy(t => t.StartDate)
            .Take(3).ToListAsync();

        ViewBag.MyReview = userId == null ? null : d.Reviews.FirstOrDefault(r => r.UserId == userId);
        ViewBag.Marks = userId == null
            ? new List<MarkType>()
            : await _db.DestinationMarks.Where(m => m.UserId == userId && m.DestinationId == id).Select(m => m.Type).ToListAsync();

        ViewBag.Related = await _db.Destinations.AsNoTracking()
            .Include(x => x.DestinationCategories).ThenInclude(dc => dc.Category)
            .Include(x => x.Reviews)
            .Where(x => x.IsActive && x.DestinationId != id)
            .OrderByDescending(x => x.Region == d.Region)
            .ThenBy(x => x.Name)
            .Take(4).ToListAsync();

        return View(d);
    }
}
