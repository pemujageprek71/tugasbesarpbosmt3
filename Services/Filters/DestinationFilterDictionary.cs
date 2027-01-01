using TA_sem3.Models;

namespace TA_sem3.Services.Filters;

// Dictionary berisi filter: key = jenis filter, value = fungsi pencocok
public class DestinationFilterDictionary
{
    private readonly Dictionary<string, Func<Destination, string, bool>> _filters = new()
    {
        ["region"] = (d, v) => d.Region.Equals(v, StringComparison.OrdinalIgnoreCase),
        ["category"] = (d, v) => d.DestinationCategories.Any(dc =>
            dc.Category != null && dc.Category.CategoryName.Equals(v, StringComparison.OrdinalIgnoreCase))
    };

    public IEnumerable<string> GetFilterTypes() => _filters.Keys;

    public IEnumerable<Destination> ApplyFilter(IEnumerable<Destination> destinations, string filterType, string? value)
    {
        if (!_filters.TryGetValue(filterType.ToLowerInvariant(), out var filter))
            throw new ArgumentException($"Jenis filter '{filterType}' tidak tersedia.");

        if (string.IsNullOrWhiteSpace(value)) return destinations;

        var v = value.Trim();
        return destinations.Where(d => filter(d, v));
    }

    // Jalankan beberapa filter sekaligus, yang kosong dilewati
    public IEnumerable<Destination> Apply(IEnumerable<Destination> destinations, IDictionary<string, string?> criteria)
    {
        foreach (var (type, value) in criteria)
            destinations = ApplyFilter(destinations, type, value);

        return destinations;
    }
}
