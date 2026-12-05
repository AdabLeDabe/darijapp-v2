namespace Identity.Application.RefreshTokens;

public sealed class RefreshTokenOptions
{
    public int LifetimeDays { get; init; } = 30;
}