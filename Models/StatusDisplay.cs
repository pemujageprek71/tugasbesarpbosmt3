using System.Globalization;

namespace TA_sem3.Models;

// Label & warna badge status untuk tampilan
public static class StatusDisplay
{
    private static readonly CultureInfo Id = new("id-ID");

    public static string Css(this TripStatus s) => s switch
    {
        TripStatus.Dibuka => "badge-on",
        TripStatus.Dibatalkan => "badge-off",
        _ => "badge-wait"
    };

    public static string Css(this ParticipantStatus s) => s switch
    {
        ParticipantStatus.Diterima => "badge-on",
        ParticipantStatus.Menunggu => "badge-wait",
        _ => "badge-off"
    };

    public static string Css(this RequestStatus s) => s switch
    {
        RequestStatus.Disetujui => "badge-on",
        RequestStatus.Menunggu => "badge-wait",
        _ => "badge-off"
    };

    public static string Label(this Trip t) => t.Status == TripStatus.Dibuka && t.RemainingQuota == 0 ? "Penuh" : t.Status.ToString();

    public static string DateRange(this Trip t)
    {
        if (t.StartDate.Date == t.EndDate.Date) return t.StartDate.ToString("d MMM yyyy", Id);
        var sameMonth = t.StartDate.Month == t.EndDate.Month && t.StartDate.Year == t.EndDate.Year;
        return sameMonth
            ? $"{t.StartDate:dd}–{t.EndDate.ToString("d MMM yyyy", Id)}"
            : $"{t.StartDate.ToString("d MMM", Id)} – {t.EndDate.ToString("d MMM yyyy", Id)}";
    }

    public static string Rupiah(this decimal? value) => value is > 0 ? "Rp" + value.Value.ToString("N0", Id) : "Hubungi pengelola";

    public static string ShortDate(this DateTime d) => d.ToLocalTime().ToString("d MMM yyyy", Id);

    public static string DisplayName(this Microsoft.AspNetCore.Identity.IdentityUser? u)
    {
        var name = u?.UserName ?? u?.Email ?? "Pengguna";
        var at = name.IndexOf('@');
        return at > 0 ? name[..at] : name;
    }

    public static string WhatsappLink(this string number, string text)
    {
        var digits = new string(number.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("0")) digits = "62" + digits[1..];
        return $"https://wa.me/{digits}?text={Uri.EscapeDataString(text)}";
    }
}
