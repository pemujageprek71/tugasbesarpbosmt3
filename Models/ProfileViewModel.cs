using TA_sem3.Services.Badges;

namespace TA_sem3.Models;

public class ProfileViewModel
{
    public string Email { get; set; } = string.Empty;
    public List<DestinationMark> Wishlist { get; set; } = new();
    public List<DestinationMark> Visited { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public List<TripParticipant> Trips { get; set; } = new();
    public List<BadgeResult> Badges { get; set; } = new();
    public OrganizerRequest? OrganizerRequest { get; set; }
    public bool IsOrganizer { get; set; }
    public int TotalHeight { get; set; }
}
