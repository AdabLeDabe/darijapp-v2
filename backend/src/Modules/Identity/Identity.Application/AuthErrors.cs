using Microsoft.AspNetCore.Identity;
using SharedKernel;

namespace Identity.Application;

public static class AuthErrors
{
    // Deliberately vague: must not reveal whether the email or the password is wrong
    public static readonly Error InvalidCredentials = new(
        ErrorType.Unauthorized, "auth.invalid_credentials", "The email or the password is incorrect.");

    // Deliberately vague: must not reveal why the token was rejected
    public static readonly Error InvalidRefreshToken = new(
        ErrorType.Unauthorized, "auth.invalid_refresh_token", "The refresh token is invalid.");

    public static Error RegistrationInvalid(IEnumerable<IdentityError> errors)
    {
        var fields = errors
            .Select(e => ToFieldError(e.Code))
            .Distinct()
            .GroupBy(e => e.Field, e => e.Code)
            .ToDictionary(g => g.Key, g => g.ToArray());

        return new Error(
            ErrorType.Invalid, "auth.registration_invalid", "The registration data is invalid.", fields);
    }

    // The email is also used as the user name, so Identity reports email problems twice
    private static (string Field, string Code) ToFieldError(string code) => code switch
    {
        nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)
            => ("email", nameof(IdentityErrorDescriber.DuplicateEmail)),
        nameof(IdentityErrorDescriber.InvalidEmail) or nameof(IdentityErrorDescriber.InvalidUserName)
            => ("email", nameof(IdentityErrorDescriber.InvalidEmail)),
        _ when code.StartsWith("Password", StringComparison.Ordinal) => ("password", code),
        _ => ("", code)
    };
}
