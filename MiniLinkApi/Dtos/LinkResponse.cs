namespace MiniLinkApi.Dtos;

public class LinkResponse
{
    public string Code { get; set; } = string.Empty;
    public string OriginalUrl { get; set; } = string.Empty;
    public string ShortUrl { get; set; } = string.Empty;
    public int Clicks { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}