# Error handling: Result and ProblemDetails

Two formats, each with its own job:

| | Used in | Role |
| --- | --- | --- |
| `Result<T>` | Domain, Application | Tells the C# code whether an operation succeeded |
| `ProblemDetails` | Api only | Standard JSON format for HTTP errors (RFC 9457) |

```
use case ──> Result<T> ──> ToHttpResult() ──> 200 + value
                                         └──> 4xx + ProblemDetails
```

Use cases know nothing about HTTP. `Api/ResultExtensions.cs` is the only place that converts a `Result` to a response.

## Result

A `Result<T>` holds either a value or an `Error`, never both. Return either one directly, and the compiler wraps it (implicit conversion):

```csharp
if (user is null)
    return AuthErrors.InvalidCredentials;  // failure

return user.Id;                            // success
```

Always check `IsSuccess` before reading `Value`, which throws on a failed result:

```csharp
var element = TestElement.Create(input.Content);
if (!element.IsSuccess)
    return element.Error;

await repository.AddElement(element.Value, token);
```

When there is nothing to return, use `Result<VoidOutput>` and `return new VoidOutput();`.

## Error

| Property | Role |
| --- | --- |
| `Type` | Category, decides the HTTP status |
| `Code` | Stable identifier the frontend relies on, e.g. `auth.invalid_credentials` |
| `Message` | Explanation for developers, not shown to users |
| `Fields` | Optional, error codes by input field |

| `ErrorType` | HTTP status |
| --- | --- |
| `Invalid` | 400 |
| `Unauthorized` | 401 |
| `Forbidden` | 403 |
| `NotFound` | 404 |

## What the client receives

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Validation failed",
  "status": 400,
  "detail": "The registration data is invalid.",
  "errors": { "email": ["DuplicateEmail"] },
  "code": "auth.registration_invalid",
  "traceId": "00-461c..."
}
```

`errors` is only present when the error has `Fields`.

Errors that don't come from a use case use the same format, but without a `code`. This is configured in `Program.cs`:

| Case | Status |
| --- | --- |
| Malformed JSON, missing or `null` field | 400 |
| Missing or invalid access token | 401 |
| Unknown route | 404 |
| Unhandled exception | 500 |

## Adding an error

1. Declare it in the module's error class (`AuthErrors`, `ContentErrors`), with a `<module>.<reason>` code:
   ```csharp
   public static readonly Error LessonNotFound = new(
       ErrorType.NotFound, "content.lesson_not_found", "The lesson does not exist.");
   ```
2. Return it from the use case or the domain.
3. If users can see it, add its French message to `MESSAGES` in `frontend/src/app/core/api-problem.ts`. Codes without a message show a generic one.

Need a new HTTP status? Add a value to `ErrorType` and map it in `ResultExtensions.cs`.

## Result or exception?

- **`Result`**: expected failures, such as a wrong password or an item that doesn't exist.
- **Exception**: bugs and broken infrastructure, such as a missing role or an unreachable database. Don't catch them in use cases: they become a 500.
