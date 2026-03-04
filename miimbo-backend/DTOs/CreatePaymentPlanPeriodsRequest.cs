namespace miimbo_backend.DTOs;

public record CreatePaymentPlanPeriodsRequest(
    int IdPaymentPlan,
    int CreatedBy,
    List<CreatePaymentPlanPeriodItemRequest> Periods
);
