namespace miimbo_backend.DTOs;

public record CreatePaymentPlanPeriodItemRequest(
    short PeriodNumber,
    decimal AnnualEffectiveRate,
    decimal PeriodicEffectiveRate,
    decimal? AccumulatedAdjustmentIndex = 0,
    decimal? PeriodInflation = 0,
    string? GracePeriodType = null,
    decimal? InitialBalance = null,
    decimal? IndexedInitialBalance = null,
    decimal? InterestAmount = null,
    decimal? InstallmentAmount = null,
    decimal? PrincipalAmortization = null,
    decimal? PrepaymentAmount = 0,
    decimal? DesgravamenInsuranceAmount = null,
    decimal? AllRiskInsuranceAmount = null,
    decimal? CommissionFee = null,
    decimal? PostageFee = null,
    decimal? AdminFee = null,
    decimal? FinalBalance = null,
    decimal? CashFlow = null
);
