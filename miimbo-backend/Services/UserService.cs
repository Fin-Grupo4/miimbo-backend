using miimbo_backend.DTOs;
using miimbo_backend.Models;
using miimbo_backend.Repositories;

namespace miimbo_backend.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<(bool Ok, string Message, User? User)> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var existing = await _userRepo.GetByEmailAsync(request.Email, ct);
        if (existing != null)
            return (false, "El correo ya está registrado", null);

        var user = new User
        {
            Name = request.Name.Trim(),
            Lastname = request.Lastname.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _userRepo.CreateAsync(user, ct);
        return (true, "Usuario creado correctamente", user);
    }

    public async Task<(bool Ok, string Message, User? User)> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user == null)
            return (false, "Correo o contraseña incorrectos", null);

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            return (false, "Correo o contraseña incorrectos", null);

        return (true, "Sesión iniciada", user);
    }
}
