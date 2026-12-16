using Identity.Application.Login;
using Identity.Application.Refresh;

namespace Identity.Application.Token;

public sealed class AuthTokensIssuer(
    ITokenIssuer accessTokenIssuer,
    IRefreshTokenRepository refreshTokens,
    TimeProvider clock)
{
    public async Task<IssuedTokens> IssueAsync(
        AppUser user,
        IReadOnlyCollection<string> roles,
        DateTimeOffset refreshTokenExpiresAt,
        CancellationToken ct)
    {
        var accessToken = accessTokenIssuer.Issue(user, roles);

        var refreshValue = RefreshTokenValue.New();
        var refreshToken = RefreshToken.Create(
            user.Id, RefreshTokenValue.Hash(refreshValue), clock.GetUtcNow(), refreshTokenExpiresAt);
        await refreshTokens.AddAsync(refreshToken, ct);

        return new IssuedTokens(accessToken.Value, accessToken.ExpiresAt, refreshValue, refreshToken.ExpiresAt);
    }
}