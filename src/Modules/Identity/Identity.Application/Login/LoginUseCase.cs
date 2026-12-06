using Identity.Application.Refresh;
using Identity.Application.Token;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SharedKernel;

namespace Identity.Application.Login;

public class LoginUseCase(
    UserManager<AppUser> userManager,
    AuthTokensIssuer authTokensIssuer,
    ITokenIssuer tokenIssuer,
    IRefreshTokenRepository refreshTokensRepository,
    IOptions<RefreshTokenOptions> refreshTokenOptions,
    TimeProvider clock)
    : IUseCase<LoginInput, LoginOutput>
{
    public async Task<Result<LoginOutput>> ExecuteAsync(LoginInput input, CancellationToken token)
    {
        var user = await userManager.FindByEmailAsync(input.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, input.Password))
        {
            return Result<LoginOutput>.Unauthorized();
        }

        var roles = await userManager.GetRolesAsync(user);
        var expiresAt = clock.GetUtcNow().AddDays(refreshTokenOptions.Value.LifetimeDays);
        
        var tokens = await authTokensIssuer.IssueAsync(user, roles.ToArray(), expiresAt, token);
        await refreshTokensRepository.SaveChangesAsync(token);
        
        return Result<LoginOutput>.Success(new LoginOutput(
            tokens.AccessToken, tokens.AccessTokenExpiresAt,
            tokens.RefreshToken, tokens.RefreshTokenExpiresAt));
    }
}