using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TA_sem3.Models;

// Open trip: kuota & status dijaga lewat method, bukan diubah bebas dari luar
public class Trip : IValidatableObject
{
    public int TripId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Pilih gunung tujuan.")]
    public int DestinationId { get; set; }
    [ValidateNever] public Destination? Destination { get; set; }

    [ValidateNever] public string OrganizerId { get; set; } = string.Empty;
    [ValidateNever] public IdentityUser? Organizer { get; set; }

    [Required(ErrorMessage = "Judul trip wajib diisi.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "Judul 5–120 karakter.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Itinerary wajib diisi.")]
    [StringLength(2000, ErrorMessage = "Itinerary maksimal 2.000 karakter.")]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(14);

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(15);

    [Required(ErrorMessage = "Titik kumpul wajib diisi.")]
    [StringLength(150)]
    public string MeetingPoint { get; set; } = string.Empty;

    [Range(1, 200, ErrorMessage = "Kuota 1–200 orang.")]
    public int Quota { get; set; } = 10;

    [Range(0, 100000000, ErrorMessage = "Biaya tidak boleh negatif.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Nomor WhatsApp wajib diisi.")]
    [RegularExpression(@"^(\+62|62|0)8[0-9]{7,12}$", ErrorMessage = "Format nomor WA tidak valid, contoh 081234567890.")]
    public string ContactWhatsapp { get; set; } = string.Empty;

    public TripStatus Status { get; private set; } = TripStatus.Dibuka;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ValidateNever] public ICollection<TripParticipant> Participants { get; set; } = new List<TripParticipant>();

    public int AcceptedCount => Participants.Count(p => p.Status == ParticipantStatus.Diterima);
    public int PendingCount => Participants.Count(p => p.Status == ParticipantStatus.Menunggu);
    public int RemainingQuota => Math.Max(0, Quota - AcceptedCount);
    public bool IsUpcoming => StartDate.Date >= DateTime.Today;
    public bool IsOpen => Status == TripStatus.Dibuka && IsUpcoming && RemainingQuota > 0;
    public bool IsOrganizedBy(string? userId) => userId != null && OrganizerId == userId;

    public TripParticipant? FindParticipant(string? userId) => Participants.FirstOrDefault(p => p.UserId == userId);

    public TripParticipant Join(string userId, string? note)
    {
        if (IsOrganizedBy(userId)) throw new InvalidOperationException("Kamu pengelola trip ini.");
        if (!IsOpen) throw new InvalidOperationException("Trip ini sudah tidak menerima peserta.");

        var existing = FindParticipant(userId);
        if (existing != null)
        {
            if (existing.IsActive) throw new InvalidOperationException("Kamu sudah terdaftar di trip ini.");
            if (existing.Status == ParticipantStatus.Ditolak) throw new InvalidOperationException("Permintaanmu sebelumnya ditolak pengelola.");
            existing.SetStatus(ParticipantStatus.Menunggu);
            existing.Note = note;
            existing.JoinedAt = DateTime.UtcNow;
            return existing;
        }

        var p = new TripParticipant { UserId = userId, Note = note };
        Participants.Add(p);
        return p;
    }

    public void Leave(string userId)
    {
        var p = FindParticipant(userId);
        if (p == null || !p.IsActive) throw new InvalidOperationException("Kamu tidak terdaftar di trip ini.");
        p.SetStatus(ParticipantStatus.Batal);
    }

    public void Accept(string userId)
    {
        var p = FindParticipant(userId) ?? throw new InvalidOperationException("Peserta tidak ditemukan.");
        if (p.Status == ParticipantStatus.Diterima) return;
        if (RemainingQuota <= 0) throw new InvalidOperationException("Kuota trip sudah penuh.");
        p.SetStatus(ParticipantStatus.Diterima);
    }

    public void Reject(string userId)
    {
        var p = FindParticipant(userId) ?? throw new InvalidOperationException("Peserta tidak ditemukan.");
        p.SetStatus(ParticipantStatus.Ditolak);
    }

    public void ChangeStatus(TripStatus status)
    {
        if (Status is TripStatus.Dibatalkan or TripStatus.Selesai)
            throw new InvalidOperationException("Trip yang sudah selesai atau dibatalkan tidak bisa diubah.");
        Status = status;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndDate.Date < StartDate.Date)
            yield return new ValidationResult("Tanggal pulang tidak boleh sebelum tanggal berangkat.", new[] { nameof(EndDate) });
    }
}
