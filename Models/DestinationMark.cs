using Microsoft.AspNetCore.Identity;

namespace TA_sem3.Models;

// Tanda "Mau ke sini" / "Sudah pernah" dari pengguna
public class DestinationMark
{
    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    public int DestinationId { get; set; }
    public Destination? Destination { get; set; }

    public MarkType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
