using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("property_type")]
public class PropertyType
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;
}
