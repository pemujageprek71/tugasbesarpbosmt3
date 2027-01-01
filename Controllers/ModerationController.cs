using TA_sem3.Data;
using TA_sem3.Models;
using TA_sem3.Services.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

// Moderasi konten & pengajuan pengelola oleh admin
[Authorize(Roles = SeedData.AdminRole)]
public class ModerationController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _users;
    private readonly IImageStorage _images;

    public ModerationController(ApplicationDbContext db, UserManager<IdentityUser> users, IImageStorage images)
    {
        _db = db;
        _users = users;
        _images = images;
    }

    public async Task<IActionResult> Reviews()
    {
        var reviews = await _db.Reviews.AsNoTracking()
            .Include(r => r.Destination).Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();
        return View(reviews);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleReview(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return NotFound();

        // IModeratable: admin cukup tahu kontennya bisa ditampilkan/disembunyikan
        IModeratable item = review;
        if (item.Status == ContentStatus.Tampil) item.Hide(); else item.Show();
        await _db.SaveChangesAsync();

        TempData["Success"] = item.Status == ContentStatus.Tampil ? "Ulasan ditampilkan lagi." : "Ulasan disembunyikan.";
        return RedirectToAction(nameof(Reviews));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return NotFound();

        _images.Delete(review.PhotoUrl);
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Ulasan dihapus.";
        return RedirectToAction(nameof(Reviews));
    }

    public async Task<IActionResult> Organizers()
    {
        var requests = await _db.OrganizerRequests.AsNoTracking()
            .Include(r => r.User)
            .OrderBy(r => r.Status != RequestStatus.Menunggu).ThenByDescending(r => r.CreatedAt)
            .ToListAsync();
        return View(requests);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideOrganizer(int id, bool approve, string? note)
    {
        var request = await _db.OrganizerRequests.Include(r => r.User).FirstOrDefaultAsync(r => r.OrganizerRequestId == id);
        if (request?.User == null) return NotFound();
        if (request.Status != RequestStatus.Menunggu)
        {
            TempData["Error"] = "Pengajuan ini sudah diputuskan.";
            return RedirectToAction(nameof(Organizers));
        }

        if (approve)
        {
            request.Approve();
            if (!await _users.IsInRoleAsync(request.User, SeedData.OrganizerRole))
                await _users.AddToRoleAsync(request.User, SeedData.OrganizerRole);
            TempData["Success"] = $"{request.User.Email} sekarang menjadi pengelola.";
        }
        else
        {
            request.Reject(note);
            TempData["Success"] = "Pengajuan ditolak.";
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Organizers));
    }

    public async Task<IActionResult> Trips()
    {
        var trips = await _db.Trips.AsNoTracking()
            .Include(t => t.Destination).Include(t => t.Organizer).Include(t => t.Participants)
            .OrderByDescending(t => t.StartDate).ToListAsync();
        return View(trips);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelTrip(int id)
    {
        var trip = await _db.Trips.FindAsync(id);
        if (trip == null) return NotFound();

        try
        {
            trip.ChangeStatus(TripStatus.Dibatalkan);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Trip dibatalkan.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Trips));
    }
}
