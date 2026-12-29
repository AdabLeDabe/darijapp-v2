namespace SharedKernel;

public enum ErrorType
{
    Invalid,
    Unauthorized,
    Forbidden,
    NotFound
}

/// <param name="Type">Category of the error, used by the API to pick the HTTP status code.</param>
/// <param name="Code">Stable identifier that clients can rely on, e.g. "auth.invalid_credentials".</param>
/// <param name="Message">Description meant for developers, not for end users.</param>
/// <param name="Fields">Error codes grouped by input field, for validation errors.</param>
public sealed record Error(
    ErrorType Type,
    string Code,
    string Message,
    IReadOnlyDictionary<string, string[]>? Fields = null);
