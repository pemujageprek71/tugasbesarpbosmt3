using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TA_sem3.Models;

// Induk semua konten buatan pengguna
public abstract class UserContent : IModeratable
{
    public string UserId { get; set; } = string.Empty;
    [ValidateNever] public IdentityUser? User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ContentStatus Status { get; private set; } = ContentStatus.Tampil;

    public bool IsVisible => Status == ContentStatus.Tampil;
    public bool IsOwnedBy(string? userId) => userId != null && UserId == userId;

    public void Show() => Status = ContentStatus.Tampil;
    public void Hide() => Status = ContentStatus.Disembunyikan;

    // Ringkasan untuk daftar moderasi, tiap turunan punya versinya sendiri
    public abstract string Summary { get; }
}
