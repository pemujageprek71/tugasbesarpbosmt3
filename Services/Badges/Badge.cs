namespace TA_sem3.Services.Badges;

// Data aktivitas pengguna untuk menilai badge
public record BadgeContext(int VisitedCount, int MaxHeight, int ReviewCount, int TripCount);

public record BadgeResult(Badge Badge, bool Earned);

// Tiap badge punya aturan sendiri (polymorphism)
public abstract class Badge
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public virtual string Icon => "mountain";

    public abstract bool IsEarned(BadgeContext c);
}

public class PendakiPemulaBadge : Badge
{
    public override string Name => "Pendaki Pemula";
    public override string Description => "Menandai 1 gunung yang sudah dikunjungi.";
    public override string Icon => "hiking";
    public override bool IsEarned(BadgeContext c) => c.VisitedCount >= 1;
}

public class PenjelajahJabarBadge : Badge
{
    public override string Name => "Penjelajah Jabar";
    public override string Description => "Sudah mengunjungi 5 gunung di Jawa Barat.";
    public override string Icon => "compass";
    public override bool IsEarned(BadgeContext c) => c.VisitedCount >= 5;
}

public class AtapJabarBadge : Badge
{
    public override string Name => "Atap Jabar";
    public override string Description => "Pernah ke gunung setinggi 3.000 mdpl ke atas.";
    public override bool IsEarned(BadgeContext c) => c.MaxHeight >= 3000;
}

public class PengulasAktifBadge : Badge
{
    public override string Name => "Pengulas Aktif";
    public override string Description => "Menulis 3 ulasan destinasi.";
    public override string Icon => "star";
    public override bool IsEarned(BadgeContext c) => c.ReviewCount >= 3;
}

public class AnakTripBadge : Badge
{
    public override string Name => "Anak Trip";
    public override string Description => "Diterima di satu open trip.";
    public override string Icon => "users";
    public override bool IsEarned(BadgeContext c) => c.TripCount >= 1;
}
