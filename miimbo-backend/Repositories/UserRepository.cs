using Microsoft.EntityFrameworkCore;
using miimbo_backend.Data;
using miimbo_backend.Models;

namespace miimbo_backend.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MiimboDbContext _db;

    public UserRepository(MiimboDbContext db) => _db = db;

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<User> CreateAsync(User user, CancellationToken ct = default)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return user;
    }
}
