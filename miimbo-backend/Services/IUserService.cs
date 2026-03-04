using miimbo_backend.DTOs;
using miimbo_backend.Models;

namespace miimbo_backend.Services;

public interface IUserService
{
    Task<(bool Ok, string Message, User? User)> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<(bool Ok, string Message, User? User)> LoginAsync(LoginRequest request, CancellationToken ct = default);
}
