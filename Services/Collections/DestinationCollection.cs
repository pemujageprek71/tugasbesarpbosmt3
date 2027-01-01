using System.Collections;
using TA_sem3.Models;

namespace TA_sem3.Services.Collections;

// Abstract class pembungkus List<Destination>
public abstract class DestinationCollectionBase : IEnumerable<Destination>
{
    protected readonly List<Destination> destinations;

    protected DestinationCollectionBase(IEnumerable<Destination> data)
    {
        destinations = data.ToList();
    }

    public abstract IEnumerable<Destination> GetItems();

    public int GetTotal() => destinations.Count;

    public IEnumerable<Destination> GetActive() => destinations.Where(d => d.IsActive);

    public IEnumerator<Destination> GetEnumerator() => GetItems().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public class DestinationCollection : DestinationCollectionBase
{
    public DestinationCollection(IEnumerable<Destination> data) : base(data) { }

    public override IEnumerable<Destination> GetItems() => destinations;

    public int GetActiveCount() => GetActive().Count();

    public int GetInactiveCount() => GetTotal() - GetActiveCount();

    public int GetRegionCount() => destinations
        .Select(d => d.Region)
        .Where(r => !string.IsNullOrWhiteSpace(r))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Count();

    public IEnumerable<Destination> GetByRegion(string region)
        => destinations.Where(d => d.Region.Equals(region, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Destination> GetFeatured(int limit) => GetActive().Take(limit);

    public IEnumerable<Destination> SortByName() => destinations.OrderBy(d => d.Name);
}
