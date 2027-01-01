using TA_sem3.Data;
using TA_sem3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

// Wishlist "Mau ke sini" & "Sudah pernah"
[Authorize]
public class MarksController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _users;

    public MarksController(ApplicationDbContext db, UserManager<IdentityUser> users)
    {
        _db = db;
        _users = users;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int destinationId, MarkType type, string? returnUrl = null)
    {
        if (!await _db.Destinations.AnyAsync(d => d.DestinationId == destinationId && d.IsActive)) return NotFound();

        var userId = _users.GetUserId(User)!;
        var mark = await _db.DestinationMarks.FindAsync(userId, destinationId, type);

        if (mark != null)
        {
            _db.DestinationMarks.Remove(mark);
            TempData["Success"] = type == MarkType.Wishlist ? "Dihapus dari wishlist." : "Tanda \"sudah pernah\" dihapus.";
        }
        else
        {
            _db.DestinationMarks.Add(new DestinationMark { UserId = userId, DestinationId = destinationId, Type = type });

            // Sudah dikunjungi = keluar dari wishlist
            if (type == MarkType.Visited)
            {
                var wish = await _db.DestinationMarks.FindAsync(userId, destinationId, MarkType.Wishlist);
                if (wish != null) _db.DestinationMarks.Remove(wish);
            }
            TempData["Success"] = type == MarkType.Wishlist ? "Masuk wishlist kamu." : "Tercatat di Jejak Pendakian kamu.";
        }

        await _db.SaveChangesAsync();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Details", "Destinations", new { id = destinationId });
    }
}
