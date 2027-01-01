namespace TA_sem3.Services.Badges;

public class BadgeService
{
    private readonly List<Badge> _badges = new()
    {
        new PendakiPemulaBadge(),
        new PenjelajahJabarBadge(),
        new AtapJabarBadge(),
        new PengulasAktifBadge(),
        new AnakTripBadge()
    };

    public IReadOnlyList<Badge> All => _badges;

    public List<BadgeResult> Evaluate(BadgeContext context)
        => _badges.Select(b => new BadgeResult(b, b.IsEarned(context))).ToList();
}
