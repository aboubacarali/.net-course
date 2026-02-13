using System.ComponentModel.DataAnnotations;

namespace MiniLinkApi.Dtos;

public class CreateLinkRequest
{
    [Required]
    [Url]
    public string OriginalUrl { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? CustomCode { get; set; }
}