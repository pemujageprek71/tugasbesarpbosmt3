using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TA_sem3.Models;

public class OrganizerRequest
{
    public int OrganizerRequestId { get; set; }

    [ValidateNever] public string UserId { get; set; } = string.Empty;
    [ValidateNever] public IdentityUser? User { get; set; }

    [Required(ErrorMessage = "Nama komunitas / penyelenggara wajib diisi.")]
    [StringLength(100)]
    public string CommunityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nomor WhatsApp wajib diisi.")]
    [RegularExpression(@"^(\+62|62|0)8[0-9]{7,12}$", ErrorMessage = "Format nomor WA tidak valid, contoh 081234567890.")]
    public string Whatsapp { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ceritakan pengalamanmu mengelola trip.")]
    [StringLength(1000, MinimumLength = 20, ErrorMessage = "Pengalaman 20–1.000 karakter.")]
    public string Experience { get; set; } = string.Empty;

    public RequestStatus Status { get; private set; } = RequestStatus.Menunggu;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; private set; }

    [StringLength(300)]
    public string? AdminNote { get; private set; }

    public void Approve()
    {
        Status = RequestStatus.Disetujui;
        ReviewedAt = DateTime.UtcNow;
        AdminNote = null;
    }

    public void Reject(string? note)
    {
        Status = RequestStatus.Ditolak;
        ReviewedAt = DateTime.UtcNow;
        AdminNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }
}
