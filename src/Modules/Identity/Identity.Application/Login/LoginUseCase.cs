using Identity.Application.RefreshTokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SharedKernel;

namespace Identity.Application.Login;

public class LoginUseCase(
    UserManager<AppUser> userManager,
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
        var accessToken = tokenIssuer.Issue(user, roles.ToArray());
        
        var now = clock.GetUtcNow();
        var refreshValue = RefreshTokenValue.New();
        var refreshToken = RefreshToken.Create(
            user.Id, RefreshTokenValue.Hash(refreshValue), now, now.AddDays(refreshTokenOptions.Value.LifetimeDays));

        await refreshTokensRepository.AddAsync(refreshToken, token);
        await refreshTokensRepository.SaveChangesAsync(token);
        
        return Result<LoginOutput>.Success(
            new LoginOutput(
                accessToken.Value,
                accessToken.ExpiresAt,
                refreshValue,
                refreshToken.ExpiresAt));
    }
}