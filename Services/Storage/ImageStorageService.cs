namespace TA_sem3.Services.Storage;

// Simpan foto ke wwwroot/images/<folder> (JPG/PNG/WebP, maks 5 MB)
public class ImageStorageService : IImageStorage
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly string[] AllowedExt = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly IWebHostEnvironment _env;
    public ImageStorageService(IWebHostEnvironment env) => _env = env;

    public async Task<(string? Url, string? Error)> SaveAsync(IFormFile? file, string folder)
    {
        if (file == null || file.Length == 0) return (null, null);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExt.Contains(ext) || !file.ContentType.StartsWith("image/"))
            return (null, "Format foto harus JPG, PNG, atau WebP.");
        if (file.Length > MaxBytes)
            return (null, "Ukuran foto maksimal 5 MB.");

        var dir = Path.Combine(_env.WebRootPath, "images", folder);
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using var fs = File.Create(Path.Combine(dir, name));
        await file.CopyToAsync(fs);
        return ($"/images/{folder}/{name}", null);
    }

    public void Delete(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith("/images/") || url.Contains("..")) return;
        if (!url.StartsWith("/images/destinasi/") && !url.StartsWith("/images/ulasan/")) return;

        var path = Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(path)) File.Delete(path);
    }
}
