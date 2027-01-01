namespace TA_sem3.Services.Generic;

// Hasil pagination untuk tipe apa pun
public class PageResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }

    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalItems / PageSize) : 0;
    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;
}

public class GenericCollectionService<T>
{
    private readonly List<T> _data;

    public GenericCollectionService(IEnumerable<T> items)
    {
        _data = items.ToList();
    }

    public IEnumerable<T> GetAll() => _data;

    public IEnumerable<T> Filter(Func<T, bool> predicate) => _data.Where(predicate);

    public PageResult<T> GetPage(int page, int pageSize)
    {
        if (pageSize < 1) pageSize = 10;

        var totalPages = Math.Max(1, (int)Math.Ceiling((double)_data.Count / pageSize));
        page = Math.Clamp(page, 1, totalPages);

        return new PageResult<T>
        {
            Items = _data.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            TotalItems = _data.Count,
            CurrentPage = page,
            PageSize = pageSize
        };
    }
}
