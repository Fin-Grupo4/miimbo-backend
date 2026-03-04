namespace miimbo_backend.DTOs;

public record CreatePropertyRequest(
    string Name,
    string Code,
    int IdPropertyType,
    decimal TotalPropertyPrice,
    decimal? PropertyPrice,
    short? NumberDepartments,
    int IdCurrency,
    string Address,
    string District,
    string Province,
    decimal TotalArea,
    int CreatedBy
);
