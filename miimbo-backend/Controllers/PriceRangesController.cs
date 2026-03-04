using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using miimbo_backend.Data;

namespace miimbo_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceRangesController : ControllerBase
{
    private readonly MiimboDbContext _db;

    public PriceRangesController(MiimboDbContext db) => _db = db;

    [HttpGet("bbp")]
    public async Task<IActionResult> GetBbp(CancellationToken ct)
        => Ok(await _db.PriceRangesBbp.ToListAsync(ct));

    [HttpGet("bfh")]
    public async Task<IActionResult> GetBfh(CancellationToken ct)
        => Ok(await _db.PriceRangesBfh.ToListAsync(ct));
}
