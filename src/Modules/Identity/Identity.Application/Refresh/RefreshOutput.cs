namespace Identity.Application.Refresh;

public sealed record RefreshOutput(
    string AccessToken, DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken, DateTimeOffset RefreshTokenExpiresAt);