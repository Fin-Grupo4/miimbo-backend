using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("currency")]
public class Currency
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("symbol")]
    public string Symbol { get; set; } = string.Empty;
}
