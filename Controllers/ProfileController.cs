using TA_sem3.Data;
using TA_sem3.Models;
using TA_sem3.Services.Badges;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;
    private readonly BadgeService _badges;

    public ProfileController(ApplicationDbContext db, UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn, BadgeService badges)
    {
        _db = db;
        _users = users;
        _signIn = signIn;
        _badges = badges;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();

        var isOrganizer = await _users.IsInRoleAsync(user, SeedData.OrganizerRole);

        // Pengajuan baru disetujui: segarkan cookie supaya menu Pengelola langsung muncul
        if (isOrganizer && !User.IsInRole(SeedData.OrganizerRole))
        {
            await _signIn.RefreshSignInAsync(user);
            return RedirectToAction(nameof(Index));
        }

        var marks = await _db.DestinationMarks.AsNoTracking()
            .Include(m => m.Destination)
            .Where(m => m.UserId == user.Id)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        var vm = new ProfileViewModel
        {
            Email = user.Email ?? user.UserName ?? "",
            IsOrganizer = isOrganizer,
            Wishlist = marks.Where(m => m.Type == MarkType.Wishlist).ToList(),
            Visited = marks.Where(m => m.Type == MarkType.Visited).ToList(),
            Reviews = await _db.Reviews.AsNoTracking().Include(r => r.Destination)
                .Where(r => r.UserId == user.Id).OrderByDescending(r => r.CreatedAt).ToListAsync(),
            Trips = await _db.TripParticipants.AsNoTracking().Include(p => p.Trip).ThenInclude(t => t!.Destination)
                .Where(p => p.UserId == user.Id).OrderByDescending(p => p.JoinedAt).ToListAsync(),
            OrganizerRequest = await _db.OrganizerRequests.AsNoTracking()
                .Where(r => r.UserId == user.Id).OrderByDescending(r => r.CreatedAt).FirstOrDefaultAsync()
        };

        vm.TotalHeight = vm.Visited.Sum(m => m.Destination?.Height ?? 0);
        vm.Badges = _badges.Evaluate(new BadgeContext(
            VisitedCount: vm.Visited.Count,
            MaxHeight: vm.Visited.Select(m => m.Destination?.Height ?? 0).DefaultIfEmpty(0).Max(),
            ReviewCount: vm.Reviews.Count,
            TripCount: vm.Trips.Count(p => p.Status == ParticipantStatus.Diterima)));

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> ApplyOrganizer()
    {
        var block = await BlockReasonAsync();
        if (block != null) { TempData["Error"] = block; return RedirectToAction(nameof(Index)); }
        return View(new OrganizerRequest());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyOrganizer([Bind("CommunityName,Whatsapp,Experience")] OrganizerRequest model)
    {
        var block = await BlockReasonAsync();
        if (block != null) { TempData["Error"] = block; return RedirectToAction(nameof(Index)); }
        if (!ModelState.IsValid) return View(model);

        model.UserId = _users.GetUserId(User)!;
        _db.OrganizerRequests.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Pengajuan terkirim. Admin akan meninjaunya.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> BlockReasonAsync()
    {
        if (User.IsInRole(SeedData.OrganizerRole)) return "Kamu sudah menjadi pengelola.";
        var userId = _users.GetUserId(User);
        var pending = await _db.OrganizerRequests.AnyAsync(r => r.UserId == userId && r.Status == RequestStatus.Menunggu);
        return pending ? "Pengajuanmu masih ditinjau admin." : null;
    }
}
