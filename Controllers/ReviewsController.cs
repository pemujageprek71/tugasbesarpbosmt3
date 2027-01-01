using TA_sem3.Data;
using TA_sem3.Models;
using TA_sem3.Services.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _users;
    private readonly IImageStorage _images;

    public ReviewsController(ApplicationDbContext db, UserManager<IdentityUser> users, IImageStorage images)
    {
        _db = db;
        _users = users;
        _images = images;
    }

    // Tambah atau ubah ulasan (1 ulasan per pengguna per gunung)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(int destinationId, int rating, string? comment, IFormFile? photo, bool removePhoto = false)
    {
        var dest = await _db.Destinations.FindAsync(destinationId);
        if (dest == null || !dest.IsActive) return NotFound();

        comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        if (rating is < 1 or > 5) return Back(destinationId, error: "Pilih rating 1–5 bintang dulu.");
        if (comment?.Length > 1000) return Back(destinationId, error: "Ulasan maksimal 1.000 karakter.");

        var (url, err) = await _images.SaveAsync(photo, "ulasan");
        if (err != null) return Back(destinationId, error: err);

        var userId = _users.GetUserId(User)!;
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.DestinationId == destinationId && r.UserId == userId);

        if (review == null)
        {
            review = new Review { DestinationId = destinationId, UserId = userId, Rating = rating, Comment = comment, PhotoUrl = url };
            _db.Reviews.Add(review);
        }
        else
        {
            review.Rating = rating;
            review.Comment = comment;
            review.UpdatedAt = DateTime.UtcNow;
            if (url != null || removePhoto)
            {
                _images.Delete(review.PhotoUrl);
                review.PhotoUrl = url;
            }
        }

        await _db.SaveChangesAsync();
        return Back(destinationId, success: "Terima kasih, ulasanmu tersimpan.");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return NotFound();
        if (!review.IsOwnedBy(_users.GetUserId(User)) && !User.IsInRole(SeedData.AdminRole)) return Forbid();

        _images.Delete(review.PhotoUrl);
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return Back(review.DestinationId, success: "Ulasan dihapus.");
    }

    private IActionResult Back(int destinationId, string? success = null, string? error = null)
    {
        if (success != null) TempData["Success"] = success;
        if (error != null) TempData["Error"] = error;
        return Redirect(Url.Action("Details", "Destinations", new { id = destinationId }) + "#ulasan");
    }
}
