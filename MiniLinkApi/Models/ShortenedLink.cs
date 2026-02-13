using System.ComponentModel.DataAnnotations;

namespace MiniLinkApi.Models;

public class ShortenedLink
{
    public int Id { get; set; }

    [Required]
    [Url]
    [MaxLength(2048)]
    public string OriginalUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public int Clicks { get; set; } = 0;
}