using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniLinkApi.Data;

namespace MiniLinkApi.Controllers;

[ApiController]
public class RedirectController : ControllerBase
{
    private readonly AppDbContext _db;

    public RedirectController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("r/{code}")]
    public async Task<IActionResult> RedirectToOriginal(string code)
    {
        var link = await _db.Links.FirstOrDefaultAsync(x => x.Code == code);
        if (link is null) return NotFound();

        link.Clicks += 1;
        await _db.SaveChangesAsync();

        return Redirect(link.OriginalUrl); // 302
    }
}