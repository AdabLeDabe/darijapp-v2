using Identity.Application.Refresh;
using SharedKernel;

namespace Identity.Application.Logout;

public sealed class LogoutUseCase(IRefreshTokenRepository refreshTokens, TimeProvider clock)
    : IUseCase<LogoutInput, VoidOutput>
{
    public async Task<Result<VoidOutput>> ExecuteAsync(LogoutInput input, CancellationToken ct)
    {
        var stored = await refreshTokens.FindByHashAsync(RefreshTokenValue.Hash(input.RefreshToken), ct);
        if (stored is not null)
        {
            stored.Revoke(clock.GetUtcNow());
            await refreshTokens.SaveChangesAsync(ct);
        }
        return Result<VoidOutput>.Success(new());
    }
}