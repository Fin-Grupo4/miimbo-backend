using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("bono")]
public class Bono
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;
}
