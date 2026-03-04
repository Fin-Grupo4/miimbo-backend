using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("price_range_bfh")]
public class PriceRangeBfh
{
    [Column("id")]
    public int Id { get; set; }

    [Column("higher_price")]
    public decimal HigherPrice { get; set; }

    [Column("bonus_amount")]
    public decimal BonusAmount { get; set; }

    [Column("minimum_savings")]
    public decimal MinimumSavings { get; set; }

    [Column("maximum_savings")]
    public decimal? MaximumSavings { get; set; }

    [Column("id_bono")]
    public int IdBono { get; set; }
}
