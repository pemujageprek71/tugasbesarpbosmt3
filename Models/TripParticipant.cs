using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TA_sem3.Models;

public class TripParticipant
{
    public int TripId { get; set; }
    [ValidateNever] public Trip? Trip { get; set; }

    public string UserId { get; set; } = string.Empty;
    [ValidateNever] public IdentityUser? User { get; set; }

    public ParticipantStatus Status { get; private set; } = ParticipantStatus.Menunggu;

    [StringLength(300)]
    public string? Note { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive => Status is ParticipantStatus.Menunggu or ParticipantStatus.Diterima;

    // Status hanya diubah lewat Trip
    internal void SetStatus(ParticipantStatus status) => Status = status;
}
