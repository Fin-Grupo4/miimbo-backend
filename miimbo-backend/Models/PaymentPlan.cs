using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace miimbo_backend.Models;

[Table("payment_plan")]
public class PaymentPlan
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_property")]
    public int IdProperty { get; set; }

    [ForeignKey(nameof(IdProperty))]
    public Property Property { get; set; } = null!;

    [Column("id_client")]
    public int IdClient { get; set; }

    [ForeignKey(nameof(IdClient))]
    public Client Client { get; set; } = null!;

    [Column("id_bono")]
    public int? IdBono { get; set; }

    [ForeignKey(nameof(IdBono))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Bono? Bono { get; set; }

    [Column("down_payment_percentage")]
    public decimal DownPaymentPercentage { get; set; }

    [Column("term_years")]
    public short TermYears { get; set; }

    [Column("payment_frequency_days")]
    public short PaymentFrequencyDays { get; set; }

    [Column("days_per_year")]
    public short DaysPerYear { get; set; }

    [Column("notary_costs")]
    public decimal NotaryCosts { get; set; }

    [Column("registration_costs")]
    public decimal RegistrationCosts { get; set; }

    [Column("appraisal_cost")]
    public decimal AppraisalCost { get; set; }

    [Column("evaluation_fee")]
    public decimal EvaluationFee { get; set; }

    [Column("activation_fee")]
    public decimal ActivationFee { get; set; }

    [Column("periodic_commission_fee")]
    public decimal PeriodicCommissionFee { get; set; }

    [Column("postage_fee")]
    public decimal PostageFee { get; set; }

    [Column("admin_fee")]
    public decimal AdminFee { get; set; }

    [Column("desgravamen_insurance_percentage")]
    public decimal DesgravamenInsurancePercentage { get; set; }

    [Column("all_risk_insurance_percentage")]
    public decimal AllRiskInsurancePercentage { get; set; }

    [Column("opportunity_discount_rate")]
    public decimal OpportunityDiscountRate { get; set; }

    [Column("financing_balance")]
    public decimal? FinancingBalance { get; set; }

    [Column("loan_amount")]
    public decimal? LoanAmount { get; set; }

    [Column("installments_per_year")]
    public short? InstallmentsPerYear { get; set; }

    [Column("total_installments")]
    public short? TotalInstallments { get; set; }

    [Column("periodic_desgravamen_percentage")]
    public decimal? PeriodicDesgravamenPercentage { get; set; }

    [Column("periodic_risk_insurance_amount")]
    public decimal? PeriodicRiskInsuranceAmount { get; set; }

    [Column("total_interest")]
    public decimal? TotalInterest { get; set; }

    [Column("total_principal_amortization")]
    public decimal? TotalPrincipalAmortization { get; set; }

    [Column("total_desgravamen_insurance")]
    public decimal? TotalDesgravamenInsurance { get; set; }

    [Column("total_all_risk_insurance")]
    public decimal? TotalAllRiskInsurance { get; set; }

    [Column("total_periodic_fees")]
    public decimal? TotalPeriodicFees { get; set; }

    [Column("total_postage_and_admin_fees")]
    public decimal? TotalPostageAndAdminFees { get; set; }

    [Column("profitability_discount_rate")]
    public decimal? ProfitabilityDiscountRate { get; set; }

    [Column("operation_tir")]
    public decimal? OperationTir { get; set; }

    [Column("operation_tcea")]
    public decimal? OperationTcea { get; set; }

    [Column("operation_van")]
    public decimal? OperationVan { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    public ICollection<PaymentPlanPeriod> PaymentPlanPeriods { get; set; } = new List<PaymentPlanPeriod>();
}
