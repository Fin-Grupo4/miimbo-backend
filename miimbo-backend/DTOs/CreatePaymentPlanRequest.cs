namespace miimbo_backend.DTOs;

public record CreatePaymentPlanRequest(
    int IdProperty,
    int IdClient,
    decimal DownPaymentPercentage,
    short TermYears,
    short PaymentFrequencyDays,
    decimal DesgravamenInsurancePercentage,
    decimal AllRiskInsurancePercentage,
    decimal OpportunityDiscountRate,
    int CreatedBy,
    int? IdBono = null,
    short? DaysPerYear = 360,
    decimal? NotaryCosts = 0,
    decimal? RegistrationCosts = 0,
    decimal? AppraisalCost = 0,
    decimal? EvaluationFee = 0,
    decimal? ActivationFee = 0,
    decimal? PeriodicCommissionFee = 0,
    decimal? PostageFee = 0,
    decimal? AdminFee = 0
);
