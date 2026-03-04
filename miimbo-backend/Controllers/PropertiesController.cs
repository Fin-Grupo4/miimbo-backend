using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using miimbo_backend.Data;
using miimbo_backend.DTOs;
using miimbo_backend.Models;

namespace miimbo_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly MiimboDbContext _db;

    public PropertiesController(MiimboDbContext db) => _db = db;

    [HttpGet("types")]
    public async Task<IActionResult> GetTypes(CancellationToken ct)
        => Ok(await _db.PropertyTypes.ToListAsync(ct));

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _db.Properties
            .Include(p => p.Currency)
            .Include(p => p.PropertyType)
            .ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var property = await _db.Properties
            .Include(p => p.Currency)
            .Include(p => p.PropertyType)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        return property == null ? NotFound() : Ok(property);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePropertyRequest request, CancellationToken ct)
    {
        var property = new Property
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            IdPropertyType = request.IdPropertyType,
            TotalPropertyPrice = request.TotalPropertyPrice,
            PropertyPrice = request.PropertyPrice,
            NumberDepartments = request.NumberDepartments,
            IdCurrency = request.IdCurrency,
            Address = request.Address.Trim(),
            District = request.District.Trim(),
            Province = request.Province.Trim(),
            TotalArea = request.TotalArea,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Properties.Add(property);
        await _db.SaveChangesAsync(ct);

        await _db.Entry(property)
            .Reference(p => p.Currency)
            .LoadAsync(ct);
        await _db.Entry(property)
            .Reference(p => p.PropertyType)
            .LoadAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = property.Id }, property);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePropertyRequest request, CancellationToken ct)
    {
        var property = await _db.Properties.FindAsync([id], ct);
        if (property == null)
            return NotFound();

        property.Name = request.Name.Trim();
        property.Code = request.Code.Trim();
        property.IdPropertyType = request.IdPropertyType;
        property.TotalPropertyPrice = request.TotalPropertyPrice;
        property.PropertyPrice = request.PropertyPrice;
        property.NumberDepartments = request.NumberDepartments;
        property.IdCurrency = request.IdCurrency;
        property.Address = request.Address.Trim();
        property.District = request.District.Trim();
        property.Province = request.Province.Trim();
        property.TotalArea = request.TotalArea;
        property.UpdatedBy = request.UpdatedBy;
        property.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _db.Entry(property)
            .Reference(p => p.Currency)
            .LoadAsync(ct);
        await _db.Entry(property)
            .Reference(p => p.PropertyType)
            .LoadAsync(ct);
        return Ok(property);
    }
}
