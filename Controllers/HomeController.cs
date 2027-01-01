using TA_sem3.Data;
using TA_sem3.Services.Collections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

public class HomeController : Controller
{
    private const int FeaturedCount = 7;

    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var active = await _db.Destinations.AsNoTracking()
            .Include(d => d.DestinationCategories).ThenInclude(dc => dc.Category)
            .Where(d => d.IsActive)
            .OrderBy(d => d.DestinationId)
            .ToListAsync();

        var collection = new DestinationCollection(active);

        ViewBag.TotalDestinations = collection.GetTotal();
        ViewBag.RegionCount = collection.GetRegionCount();
        ViewBag.Regions = active.Select(d => d.Region).Distinct().OrderBy(r => r).ToList();
        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync();

        return View(collection.GetFeatured(FeaturedCount));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
