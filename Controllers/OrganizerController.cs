using TA_sem3.Data;
using TA_sem3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

// Dashboard pengelola open trip
[Authorize(Roles = SeedData.OrganizerRole)]
public class OrganizerController : Controller
{
    private const string Fields = "DestinationId,Title,Description,StartDate,EndDate,MeetingPoint,Quota,Price,ContactWhatsapp";

    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _users;

    public OrganizerController(ApplicationDbContext db, UserManager<IdentityUser> users)
    {
        _db = db;
        _users = users;
    }

    private string UserId => _users.GetUserId(User)!;

    public async Task<IActionResult> Index()
    {
        var trips = await _db.Trips.AsNoTracking()
            .Include(t => t.Destination)
            .Include(t => t.Participants)
            .Where(t => t.OrganizerId == UserId)
            .OrderByDescending(t => t.StartDate)
            .ToListAsync();
        return View(trips);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDestinationsAsync();
        var whatsapp = await _db.OrganizerRequests.Where(r => r.UserId == UserId && r.Status == RequestStatus.Disetujui)
            .Select(r => r.Whatsapp).FirstOrDefaultAsync();
        return View("Form", new Trip { ContactWhatsapp = whatsapp ?? "" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Fields)] Trip model)
    {
        if (model.StartDate.Date < DateTime.Today)
            ModelState.AddModelError(nameof(Trip.StartDate), "Tanggal berangkat tidak boleh di masa lalu.");
        if (!await _db.Destinations.AnyAsync(d => d.DestinationId == model.DestinationId && d.IsActive))
            ModelState.AddModelError(nameof(Trip.DestinationId), "Pilih gunung tujuan.");

        if (!ModelState.IsValid)
        {
            await LoadDestinationsAsync();
            return View("Form", model);
        }

        model.OrganizerId = UserId;
        _db.Trips.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Open trip berhasil dibuat.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var trip = await _db.Trips.AsNoTracking().FirstOrDefaultAsync(t => t.TripId == id && t.OrganizerId == UserId);
        if (trip == null) return NotFound();

        await LoadDestinationsAsync();
        return View("Form", trip);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(Fields)] Trip model)
    {
        var trip = await _db.Trips.Include(t => t.Participants).FirstOrDefaultAsync(t => t.TripId == id && t.OrganizerId == UserId);
        if (trip == null) return NotFound();

        if (model.Quota < trip.AcceptedCount)
            ModelState.AddModelError(nameof(Trip.Quota), $"Kuota tidak boleh kurang dari peserta yang sudah diterima ({trip.AcceptedCount}).");

        if (!ModelState.IsValid)
        {
            model.TripId = id;
            await LoadDestinationsAsync();
            return View("Form", model);
        }

        trip.DestinationId = model.DestinationId;
        trip.Title = model.Title;
        trip.Description = model.Description;
        trip.StartDate = model.StartDate;
        trip.EndDate = model.EndDate;
        trip.MeetingPoint = model.MeetingPoint;
        trip.Quota = model.Quota;
        trip.Price = model.Price;
        trip.ContactWhatsapp = model.ContactWhatsapp;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Perubahan trip disimpan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Participants(int id)
    {
        var trip = await _db.Trips.AsNoTracking()
            .Include(t => t.Destination)
            .Include(t => t.Participants).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(t => t.TripId == id && t.OrganizerId == UserId);
        if (trip == null) return NotFound();
        return View(trip);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(int id, string userId, bool accept)
    {
        var trip = await _db.Trips.Include(t => t.Participants).FirstOrDefaultAsync(t => t.TripId == id && t.OrganizerId == UserId);
        if (trip == null) return NotFound();

        try
        {
            if (accept) trip.Accept(userId); else trip.Reject(userId);
            await _db.SaveChangesAsync();
            TempData["Success"] = accept ? "Peserta diterima." : "Peserta ditolak.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Participants), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, TripStatus status)
    {
        var trip = await _db.Trips.FirstOrDefaultAsync(t => t.TripId == id && t.OrganizerId == UserId);
        if (trip == null) return NotFound();

        try
        {
            trip.ChangeStatus(status);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Status trip sekarang: {status}.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDestinationsAsync()
        => ViewBag.Destinations = await _db.Destinations.AsNoTracking().Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync();
}
