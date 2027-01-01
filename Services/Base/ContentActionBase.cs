using System.Diagnostics.CodeAnalysis;
using TA_sem3.Models;

namespace TA_sem3.Services.Base;

public abstract class ContentActionBase
{
    // Diwariskan ke class turunan
    protected static bool IsValidKeyword([NotNullWhen(true)] string? keyword)
        => !string.IsNullOrWhiteSpace(keyword);

    // Wajib diimplementasikan class turunan
    public abstract IEnumerable<Destination> Execute(IEnumerable<Destination> destinations, string? keyword);
}
