using TA_sem3.Models;
using TA_sem3.Services.Base;
using TA_sem3.Services.Interfaces;

namespace TA_sem3.Services;

// Inheritance (ContentActionBase) + implementasi interface (IDestinationAction)
public class DestinationActionService : ContentActionBase, IDestinationAction
{
    public override IEnumerable<Destination> Execute(IEnumerable<Destination> destinations, string? keyword)
        => Search(destinations, keyword);

    public IEnumerable<Destination> Search(IEnumerable<Destination> destinations, string? keyword)
    {
        if (!IsValidKeyword(keyword)) return destinations;

        var k = keyword.Trim();
        return destinations.Where(d => d.Name.Contains(k, StringComparison.OrdinalIgnoreCase));
    }

    public void SetActive(Destination destination, bool status) => destination.IsActive = status;

    public bool Toggle(Destination destination)
    {
        SetActive(destination, !destination.IsActive);
        return destination.IsActive;
    }
}
