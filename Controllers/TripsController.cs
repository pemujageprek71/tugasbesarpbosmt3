using TA_sem3.Data;
using TA_sem3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

public class TripsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _users;

    public TripsController(ApplicationDbContext db, UserManager<IdentityUser> users)
    {
        _db = db;
        _users = users;
    }

    // Daftar open trip mendatang
    public async Task<IActionResult> Index(int? destinationId)
    {
        var today = DateTime.Today;
        var query = _db.Trips.AsNoTracking()
            .Include(t => t.Destination)
            .Include(t => t.Participants)
            .Where(t => t.StartDate >= today && t.Status != TripStatus.Dibatalkan && t.Destination!.IsActive);

        if (destinationId.HasValue) query = query.Where(t => t.DestinationId == destinationId);

        ViewBag.Destinations = await _db.Destinations.AsNoTracking().Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync();
        ViewBag.DestinationId = destinationId;

        return View(await query.OrderBy(t => t.StartDate).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var trip = await _db.Trips.AsNoTracking()
            .Include(t => t.Destination)
            .Include(t => t.Organizer)
            .Include(t => t.Participants).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(t => t.TripId == id);
        if (trip == null) return NotFound();

        ViewBag.UserId = _users.GetUserId(User);
        ViewBag.Organizer = await _db.OrganizerRequests.AsNoTracking()
            .Where(r => r.UserId == trip.OrganizerId && r.Status == RequestStatus.Disetujui)
            .Select(r => r.CommunityName).FirstOrDefaultAsync();

        return View(trip);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int id, string? note)
    {
        var trip = await LoadAsync(id);
        if (trip == null) return NotFound();

        note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (note?.Length > 300) note = note[..300];

        try
        {
            trip.Join(_users.GetUserId(User)!, note);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Permintaan ikut trip terkirim. Tunggu konfirmasi pengelola ya.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Leave(int id)
    {
        var trip = await LoadAsync(id);
        if (trip == null) return NotFound();

        try
        {
            trip.Leave(_users.GetUserId(User)!);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Kamu batal ikut trip ini.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    private Task<Trip?> LoadAsync(int id)
        => _db.Trips.Include(t => t.Participants).FirstOrDefaultAsync(t => t.TripId == id);
}
