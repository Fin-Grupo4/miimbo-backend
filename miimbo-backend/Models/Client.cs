using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("client")]
public class Client
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("lastname")]
    public string Lastname { get; set; } = string.Empty;

    [Column("dni")]
    public string Dni { get; set; } = string.Empty;

    [Column("age")]
    public short Age { get; set; }

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("phone_number")]
    public string? PhoneNumber { get; set; }

    [Column("owns_property")]
    public bool OwnsProperty { get; set; }

    [Column("credit_history")]
    public byte CreditHistory { get; set; }

    [Column("id_currency")]
    public int IdCurrency { get; set; }

    [ForeignKey(nameof(IdCurrency))]
    public Currency Currency { get; set; } = null!;

    [Column("salary")]
    public decimal Salary { get; set; }

    [Column("family_income")]
    public decimal FamilyIncome { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }
}
