namespace Identity.Application.Refresh;

public sealed class RefreshTokenOptions
{
    public int LifetimeDays { get; init; } = 30;
}