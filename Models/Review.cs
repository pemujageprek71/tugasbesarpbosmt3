using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TA_sem3.Models;

public class Review : UserContent
{
    public int ReviewId { get; set; }

    public int DestinationId { get; set; }
    [ValidateNever] public Destination? Destination { get; set; }

    [Range(1, 5, ErrorMessage = "Rating harus 1–5 bintang.")]
    public int Rating { get; set; }

    [StringLength(1000, ErrorMessage = "Ulasan maksimal 1.000 karakter.")]
    public string? Comment { get; set; }

    [StringLength(500)]
    public string? PhotoUrl { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public override string Summary => $"{Rating}/5 · {(string.IsNullOrWhiteSpace(Comment) ? "(tanpa komentar)" : Comment)}";
}
