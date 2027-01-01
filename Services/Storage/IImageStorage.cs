namespace TA_sem3.Services.Storage;

public interface IImageStorage
{
    Task<(string? Url, string? Error)> SaveAsync(IFormFile? file, string folder);
    void Delete(string? url);
}
