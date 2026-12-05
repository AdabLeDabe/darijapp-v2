using Identity.Application.RefreshTokens;

namespace Identity.Infrastructure;

public sealed class EfRefreshTokenRepository(AuthDbContext db) : IRefreshTokenRepository
{
    public Task AddAsync(RefreshToken token, CancellationToken ct)
    {
        db.RefreshTokens.Add(token);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}