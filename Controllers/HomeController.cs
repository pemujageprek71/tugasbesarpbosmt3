using TA_sem3.Data;
using TA_sem3.Models;
using TA_sem3.Services.Collections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

public class HomeController : Controller
{
    private const int FeaturedCount = 7;
    private const int MaxPeaks = 8;

    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var active = await _db.Destinations.AsNoTracking()
            .Include(d => d.DestinationCategories).ThenInclude(dc => dc.Category)
            .Include(d => d.Reviews)
            .Where(d => d.IsActive)
            .OrderBy(d => d.DestinationId)
            .ToListAsync();

        var collection = new DestinationCollection(active);
        var today = DateTime.Today;

        // Puncak untuk profil ketinggian di hero
        ViewBag.Peaks = active.Where(d => d.Height is > 0).Take(MaxPeaks).ToList();

        ViewBag.Trips = await _db.Trips.AsNoTracking()
            .Include(t => t.Destination)
            .Include(t => t.Participants)
            .Where(t => t.Status == TripStatus.Dibuka && t.StartDate >= today && t.Destination!.IsActive)
            .OrderBy(t => t.StartDate)
            .Take(3).ToListAsync();

        var categories = await _db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync();
        ViewBag.Categories = categories.ToDictionary(
            c => c.CategoryName,
            c => active.Count(d => d.DestinationCategories.Any(dc => dc.CategoryId == c.CategoryId)));
        ViewBag.Regions = active.Select(d => d.Region).Distinct().OrderBy(r => r).ToList();

        return View(collection.GetFeatured(FeaturedCount));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
