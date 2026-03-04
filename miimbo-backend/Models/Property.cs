using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("property")]
public class Property
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("code")]
    public string Code { get; set; } = string.Empty;

    [Column("id_property_type")]
    public int IdPropertyType { get; set; }

    [ForeignKey(nameof(IdPropertyType))]
    public PropertyType PropertyType { get; set; } = null!;

    [Column("total_property_price")]
    public decimal TotalPropertyPrice { get; set; }

    [Column("property_price")]
    public decimal? PropertyPrice { get; set; }

    [Column("number_departments")]
    public short? NumberDepartments { get; set; }

    [Column("id_currency")]
    public int IdCurrency { get; set; }

    [ForeignKey(nameof(IdCurrency))]
    public Currency Currency { get; set; } = null!;

    [Column("address")]
    public string Address { get; set; } = string.Empty;

    [Column("district")]
    public string District { get; set; } = string.Empty;

    [Column("province")]
    public string Province { get; set; } = string.Empty;

    [Column("total_area")]
    public decimal TotalArea { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }
}
