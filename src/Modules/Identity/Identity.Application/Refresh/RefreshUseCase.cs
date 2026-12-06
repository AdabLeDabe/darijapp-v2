using Identity.Application.Token;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Identity.Application.Refresh;

public sealed class RefreshUseCase(
    UserManager<AppUser> userManager,
    IRefreshTokenRepository refreshTokens,
    AuthTokensIssuer authTokensIssuer,
    TimeProvider clock,
    ILogger<RefreshUseCase> logger) : IUseCase<RefreshInput, RefreshOutput>
{
    public async Task<Result<RefreshOutput>> ExecuteAsync(RefreshInput input, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var stored = await refreshTokens.FindByHashAsync(RefreshTokenValue.Hash(input.RefreshToken), ct);

        // Unknown refresh token
        if (stored is null)
        {
            return Result<RefreshOutput>.Unauthorized();
        }
        
        // Refresh token already revoked
        if (stored.RevokedAt is not null)
        {
            logger.LogWarning(
                "Revoked refresh token reused for user {UserId}. Revoking every refresh token for this user.",
                stored.UserId);
            foreach (var token in await refreshTokens.GetUnrevokedForUserAsync(stored.UserId, ct))
            {
                token.Revoke(now);
            }

            await refreshTokens.SaveChangesAsync(ct);
            return Result<RefreshOutput>.Unauthorized();
        }
        
        // Expired refresh token
        if (!stored.IsActive(now))
        {
            return Result<RefreshOutput>.Unauthorized();
        }
        
        // User doesnt exist
        var user = await userManager.FindByIdAsync(stored.UserId.ToString());
        if (user is null)
        {
            return Result<RefreshOutput>.Unauthorized();
        }
        
        // Actual refresh token
        stored.Revoke(now);
        var roles = await userManager.GetRolesAsync(user);
        var tokens = await authTokensIssuer.IssueAsync(user, roles.ToArray(), stored.ExpiresAt, ct);
        await refreshTokens.SaveChangesAsync(ct);

        return Result<RefreshOutput>.Success(new RefreshOutput(
            tokens.AccessToken, tokens.AccessTokenExpiresAt,
            tokens.RefreshToken, tokens.RefreshTokenExpiresAt));
    }
}