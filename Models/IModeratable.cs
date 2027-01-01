namespace TA_sem3.Models;

// Kontrak konten yang bisa dimoderasi admin
public interface IModeratable
{
    ContentStatus Status { get; }
    void Show();
    void Hide();
}
