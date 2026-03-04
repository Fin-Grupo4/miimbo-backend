using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using miimbo_backend.Data;
using miimbo_backend.DTOs;
using miimbo_backend.Models;

namespace miimbo_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly MiimboDbContext _db;

    public ClientsController(MiimboDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _db.Clients
            .Include(c => c.Currency)
            .ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var client = await _db.Clients
            .Include(c => c.Currency)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        return client == null ? NotFound() : Ok(client);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClientRequest request, CancellationToken ct)
    {
        var client = new Client
        {
            Name = request.Name.Trim(),
            Lastname = request.Lastname.Trim(),
            Dni = request.Dni.Trim(),
            Age = request.Age,
            Email = request.Email.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            OwnsProperty = request.OwnsProperty,
            CreditHistory = request.CreditHistory,
            IdCurrency = request.IdCurrency,
            Salary = request.Salary,
            FamilyIncome = request.FamilyIncome,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync(ct);

        var created = await _db.Clients
            .Include(c => c.Currency)
            .FirstOrDefaultAsync(c => c.Id == client.Id, ct);

        return CreatedAtAction(nameof(GetById), new { id = client.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateClientRequest request, CancellationToken ct)
    {
        var client = await _db.Clients.FindAsync([id], ct);
        if (client == null)
            return NotFound();

        client.Name = request.Name.Trim();
        client.Lastname = request.Lastname.Trim();
        client.Dni = request.Dni.Trim();
        client.Age = request.Age;
        client.Email = request.Email.Trim();
        client.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        client.OwnsProperty = request.OwnsProperty;
        client.CreditHistory = request.CreditHistory;
        client.IdCurrency = request.IdCurrency;
        client.Salary = request.Salary;
        client.FamilyIncome = request.FamilyIncome;
        client.UpdatedBy = request.UpdatedBy;
        client.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        var updated = await _db.Clients
            .Include(c => c.Currency)
            .FirstOrDefaultAsync(c => c.Id == client.Id, ct);

        return Ok(updated);
    }
}
