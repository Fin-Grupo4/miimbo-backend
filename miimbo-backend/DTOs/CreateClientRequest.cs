namespace miimbo_backend.DTOs;

public record CreateClientRequest(
    string Name,
    string Lastname,
    string Dni,
    short Age,
    string Email,
    string? PhoneNumber,
    bool OwnsProperty,
    byte CreditHistory,
    int IdCurrency,
    decimal Salary,
    decimal FamilyIncome,
    int CreatedBy
);
