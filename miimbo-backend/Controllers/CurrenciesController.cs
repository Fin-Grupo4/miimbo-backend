using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using miimbo_backend.Data;

namespace miimbo_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrenciesController : ControllerBase
{
    private readonly MiimboDbContext _db;

    public CurrenciesController(MiimboDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _db.Currencies.ToListAsync(ct));
}
