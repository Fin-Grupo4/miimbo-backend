using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using miimbo_backend.Data;
using miimbo_backend.DTOs;
using miimbo_backend.Models;

namespace miimbo_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentPlansController : ControllerBase
{
    private readonly MiimboDbContext _db;

    public PaymentPlansController(MiimboDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var plans = await _db.PaymentPlans
            .Include(p => p.Property)
                .ThenInclude(prop => prop.Currency)
            .Include(p => p.Property)
                .ThenInclude(prop => prop.PropertyType)
            .Include(p => p.Client)
            .Include(p => p.Bono)
            .Include(p => p.PaymentPlanPeriods)
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

        return Ok(plans);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var plan = await _db.PaymentPlans
            .Include(p => p.Property)
                .ThenInclude(prop => prop.Currency)
            .Include(p => p.Property)
                .ThenInclude(prop => prop.PropertyType)
            .Include(p => p.Client)
            .Include(p => p.Bono)
            .Include(p => p.PaymentPlanPeriods)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        return plan == null ? NotFound() : Ok(plan);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaymentPlanRequest request, CancellationToken ct)
    {
        var plan = new PaymentPlan
        {
            IdProperty = request.IdProperty,
            IdClient = request.IdClient,
            IdBono = request.IdBono,
            DownPaymentPercentage = request.DownPaymentPercentage,
            TermYears = request.TermYears,
            PaymentFrequencyDays = request.PaymentFrequencyDays,
            DaysPerYear = request.DaysPerYear ?? 360,
            NotaryCosts = request.NotaryCosts ?? 0,
            RegistrationCosts = request.RegistrationCosts ?? 0,
            AppraisalCost = request.AppraisalCost ?? 0,
            EvaluationFee = request.EvaluationFee ?? 0,
            ActivationFee = request.ActivationFee ?? 0,
            PeriodicCommissionFee = request.PeriodicCommissionFee ?? 0,
            PostageFee = request.PostageFee ?? 0,
            AdminFee = request.AdminFee ?? 0,
            DesgravamenInsurancePercentage = request.DesgravamenInsurancePercentage,
            AllRiskInsurancePercentage = request.AllRiskInsurancePercentage,
            OpportunityDiscountRate = request.OpportunityDiscountRate,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.PaymentPlans.Add(plan);
        await _db.SaveChangesAsync(ct);

        var created = await _db.PaymentPlans
            .Include(p => p.Property).ThenInclude(prop => prop.Currency)
            .Include(p => p.Property).ThenInclude(prop => prop.PropertyType)
            .Include(p => p.Client)
            .Include(p => p.Bono)
            .Include(p => p.PaymentPlanPeriods)
            .FirstAsync(p => p.Id == plan.Id, ct);

        return Created($"/api/paymentplans/{plan.Id}", created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePaymentPlanRequest request, CancellationToken ct)
    {
        var plan = await _db.PaymentPlans.FindAsync([id], ct);
        if (plan == null)
            return NotFound();

        plan.IdProperty = request.IdProperty;
        plan.IdClient = request.IdClient;
        plan.IdBono = request.IdBono;
        plan.DownPaymentPercentage = request.DownPaymentPercentage;
        plan.TermYears = request.TermYears;
        plan.PaymentFrequencyDays = request.PaymentFrequencyDays;
        plan.DaysPerYear = request.DaysPerYear;
        plan.NotaryCosts = request.NotaryCosts;
        plan.RegistrationCosts = request.RegistrationCosts;
        plan.AppraisalCost = request.AppraisalCost;
        plan.EvaluationFee = request.EvaluationFee;
        plan.ActivationFee = request.ActivationFee;
        plan.PeriodicCommissionFee = request.PeriodicCommissionFee;
        plan.PostageFee = request.PostageFee;
        plan.AdminFee = request.AdminFee;
        plan.DesgravamenInsurancePercentage = request.DesgravamenInsurancePercentage;
        plan.AllRiskInsurancePercentage = request.AllRiskInsurancePercentage;
        plan.OpportunityDiscountRate = request.OpportunityDiscountRate;
        plan.UpdatedBy = request.UpdatedBy;
        plan.UpdatedAt = DateTimeOffset.UtcNow;

        plan.FinancingBalance = request.FinancingBalance;
        plan.LoanAmount = request.LoanAmount;
        plan.InstallmentsPerYear = request.InstallmentsPerYear;
        plan.TotalInstallments = request.TotalInstallments;
        plan.PeriodicDesgravamenPercentage = request.PeriodicDesgravamenPercentage;
        plan.PeriodicRiskInsuranceAmount = request.PeriodicRiskInsuranceAmount;
        plan.TotalInterest = request.TotalInterest;
        plan.TotalPrincipalAmortization = request.TotalPrincipalAmortization;
        plan.TotalDesgravamenInsurance = request.TotalDesgravamenInsurance;
        plan.TotalAllRiskInsurance = request.TotalAllRiskInsurance;
        plan.TotalPeriodicFees = request.TotalPeriodicFees;
        plan.TotalPostageAndAdminFees = request.TotalPostageAndAdminFees;
        plan.ProfitabilityDiscountRate = request.ProfitabilityDiscountRate;
        plan.OperationTir = request.OperationTir;
        plan.OperationTcea = request.OperationTcea;
        plan.OperationVan = request.OperationVan;

        await _db.SaveChangesAsync(ct);

        var updated = await _db.PaymentPlans
            .Include(p => p.Property).ThenInclude(prop => prop.Currency)
            .Include(p => p.Property).ThenInclude(prop => prop.PropertyType)
            .Include(p => p.Client)
            .Include(p => p.Bono)
            .Include(p => p.PaymentPlanPeriods)
            .FirstAsync(p => p.Id == plan.Id, ct);

        return Ok(updated);
    }

    [HttpPost("periods")]
    public async Task<IActionResult> CreatePeriods([FromBody] CreatePaymentPlanPeriodsRequest request, CancellationToken ct)
    {
        var planExists = await _db.PaymentPlans.AnyAsync(p => p.Id == request.IdPaymentPlan, ct);
        if (!planExists)
            return NotFound("Plan de pagos no encontrado");

        if (request.Periods == null || request.Periods.Count == 0)
            return BadRequest("Debe enviar al menos un período.");

        var existing = await _db.PaymentPlanPeriods
            .Where(pp => pp.IdPaymentPlan == request.IdPaymentPlan)
            .ToListAsync(ct);
        if (existing.Count > 0)
        {
            _db.PaymentPlanPeriods.RemoveRange(existing);
            await _db.SaveChangesAsync(ct);
        }

        var entities = request.Periods.Select(p => new PaymentPlanPeriod
        {
            IdPaymentPlan = request.IdPaymentPlan,
            PeriodNumber = p.PeriodNumber,
            AnnualEffectiveRate = p.AnnualEffectiveRate,
            PeriodicEffectiveRate = p.PeriodicEffectiveRate,
            AccumulatedAdjustmentIndex = p.AccumulatedAdjustmentIndex ?? 0,
            PeriodInflation = p.PeriodInflation ?? 0,
            GracePeriodType = p.GracePeriodType,
            InitialBalance = p.InitialBalance,
            IndexedInitialBalance = p.IndexedInitialBalance,
            InterestAmount = p.InterestAmount,
            InstallmentAmount = p.InstallmentAmount,
            PrincipalAmortization = p.PrincipalAmortization,
            PrepaymentAmount = p.PrepaymentAmount ?? 0,
            DesgravamenInsuranceAmount = p.DesgravamenInsuranceAmount,
            AllRiskInsuranceAmount = p.AllRiskInsuranceAmount,
            CommissionFee = p.CommissionFee,
            PostageFee = p.PostageFee,
            AdminFee = p.AdminFee,
            FinalBalance = p.FinalBalance,
            CashFlow = p.CashFlow,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTimeOffset.UtcNow
        }).ToList();

        _db.PaymentPlanPeriods.AddRange(entities);
        await _db.SaveChangesAsync(ct);

        var created = await _db.PaymentPlanPeriods
            .Where(pp => pp.IdPaymentPlan == request.IdPaymentPlan)
            .OrderBy(pp => pp.PeriodNumber)
            .ToListAsync(ct);

        return Created($"/api/paymentplans/{request.IdPaymentPlan}/periods", created);
    }
}
