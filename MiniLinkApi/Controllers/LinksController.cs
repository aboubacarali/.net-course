using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniLinkApi.Data;
using MiniLinkApi.Dtos;
using MiniLinkApi.Models;
using MiniLinkApi.Services;

namespace MiniLinkApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LinksController : ControllerBase
{
    private readonly AppDbContext _db;

    public LinksController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<LinkResponse>>> GetAll()
    {
        var links = await _db.Links
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new LinkResponse
            {
                Code = x.Code,
                OriginalUrl = x.OriginalUrl,
                ShortUrl = $"{Request.Scheme}://{Request.Host}/r/{x.Code}",
                Clicks = x.Clicks,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync();

        return Ok(links);
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<LinkResponse>> GetByCode(string code)
    {
        var link = await _db.Links.FirstOrDefaultAsync(x => x.Code == code);
        if (link is null) return NotFound();

        var response = new LinkResponse
        {
            Code = link.Code,
            OriginalUrl = link.OriginalUrl,
            ShortUrl = $"{Request.Scheme}://{Request.Host}/r/{link.Code}",
            Clicks = link.Clicks,
            CreatedAtUtc = link.CreatedAtUtc
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<LinkResponse>> Create([FromBody] CreateLinkRequest request)
    {
        // [ApiController] => si request invalide => 400 auto
        var code = request.CustomCode?.Trim();

        if (!string.IsNullOrWhiteSpace(code))
        {
            var exists = await _db.Links.AnyAsync(x => x.Code == code);
            if (exists) return Conflict(new { message = "Ce code est déjà utilisé." });
        }
        else
        {
            // Génère un code unique (boucle simple)
            for (int i = 0; i < 10; i++)
            {
                var candidate = CodeGenerator.Generate();
                var exists = await _db.Links.AnyAsync(x => x.Code == candidate);
                if (!exists)
                {
                    code = candidate;
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(code))
                return StatusCode(500, new { message = "Impossible de générer un code unique." });
        }

        var entity = new ShortenedLink()
        {
            OriginalUrl = request.OriginalUrl,
            Code = code!,
            CreatedAtUtc = DateTime.UtcNow,
            Clicks = 0
        };

        _db.Links.Add(entity);
        await _db.SaveChangesAsync();

        var response = new LinkResponse
        {
            Code = entity.Code,
            OriginalUrl = entity.OriginalUrl,
            ShortUrl = $"{Request.Scheme}://{Request.Host}/r/{entity.Code}",
            Clicks = entity.Clicks,
            CreatedAtUtc = entity.CreatedAtUtc
        };

        return CreatedAtAction(nameof(GetByCode), new { code = entity.Code }, response);
    }

    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var link = await _db.Links.FirstOrDefaultAsync(x => x.Code == code);
        if (link is null) return NotFound();

        _db.Links.Remove(link);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}