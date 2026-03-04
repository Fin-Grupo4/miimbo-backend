using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("price_range_bbp")]
public class PriceRangeBbp
{
    [Column("id")]
    public int Id { get; set; }

    [Column("lower_price")]
    public decimal LowerPrice { get; set; }

    [Column("higher_price")]
    public decimal HigherPrice { get; set; }

    [Column("bonus_amount")]
    public decimal BonusAmount { get; set; }

    [Column("id_bono")]
    public int IdBono { get; set; }
}
