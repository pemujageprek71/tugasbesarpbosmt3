using TA_sem3.Models;

namespace TA_sem3.Services.Interfaces;

// Kontrak aksi terhadap destinasi
public interface IDestinationAction
{
    IEnumerable<Destination> Search(IEnumerable<Destination> destinations, string? keyword);

    void SetActive(Destination destination, bool status);

    bool Toggle(Destination destination);
}
