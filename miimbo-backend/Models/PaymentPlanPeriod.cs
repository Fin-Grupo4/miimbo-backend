using System.ComponentModel.DataAnnotations.Schema;

namespace miimbo_backend.Models;

[Table("payment_plan_period")]
public class PaymentPlanPeriod
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_payment_plan")]
    public int IdPaymentPlan { get; set; }

    [Column("period_number")]
    public short PeriodNumber { get; set; }

    [Column("annual_effective_rate")]
    public decimal AnnualEffectiveRate { get; set; }

    [Column("periodic_effective_rate")]
    public decimal PeriodicEffectiveRate { get; set; }

    [Column("accumulated_adjustment_index")]
    public decimal AccumulatedAdjustmentIndex { get; set; }

    [Column("period_inflation")]
    public decimal PeriodInflation { get; set; }

    [Column("grace_period_type")]
    public string? GracePeriodType { get; set; }

    [Column("initial_balance")]
    public decimal? InitialBalance { get; set; }

    [Column("indexed_initial_balance")]
    public decimal? IndexedInitialBalance { get; set; }

    [Column("interest_amount")]
    public decimal? InterestAmount { get; set; }

    [Column("installment_amount")]
    public decimal? InstallmentAmount { get; set; }

    [Column("principal_amortization")]
    public decimal? PrincipalAmortization { get; set; }

    [Column("prepayment_amount")]
    public decimal PrepaymentAmount { get; set; }

    [Column("desgravamen_insurance_amount")]
    public decimal? DesgravamenInsuranceAmount { get; set; }

    [Column("all_risk_insurance_amount")]
    public decimal? AllRiskInsuranceAmount { get; set; }

    [Column("commission_fee")]
    public decimal? CommissionFee { get; set; }

    [Column("postage_fee")]
    public decimal? PostageFee { get; set; }

    [Column("admin_fee")]
    public decimal? AdminFee { get; set; }

    [Column("final_balance")]
    public decimal? FinalBalance { get; set; }

    [Column("cash_flow")]
    public decimal? CashFlow { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }
}
