using TA_sem3.Models;

namespace TA_sem3.Services;

// Enkapsulasi: perubahan nama & wilayah lewat getter/setter yang memvalidasi
public class DestinationPropertyService
{
    public string GetDestinationName(Destination destination) => destination.Name;

    public string GetRegion(Destination destination) => destination.Region;

    public void SetDestinationName(Destination destination, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nama destinasi tidak boleh kosong.");

        destination.Name = name.Trim();
    }

    public void SetRegion(Destination destination, string region)
    {
        if (string.IsNullOrWhiteSpace(region))
            throw new ArgumentException("Wilayah tidak boleh kosong.");

        destination.Region = region.Trim();
    }

    // Rapikan input sebelum disimpan
    public void Normalize(Destination destination)
    {
        SetDestinationName(destination, destination.Name);
        SetRegion(destination, destination.Region);
    }

    // Salin field yang boleh diedit dari form ke entity
    public void CopyEditableFields(Destination target, Destination source)
    {
        SetDestinationName(target, source.Name);
        SetRegion(target, source.Region);
        target.Description = source.Description;
        target.Height = source.Height;
        target.Address = source.Address;
        target.TicketPrice = source.TicketPrice;
        target.OpeningHours = source.OpeningHours;
        target.MapsUrl = source.MapsUrl;
        target.Difficulty = source.Difficulty;
        target.IsActive = source.IsActive;
    }
}
