using System.Diagnostics.CodeAnalysis;

namespace SharedKernel;

/// <summary>
/// Outcome of an operation: holds a value if it succeeded, or an error if it failed, never both.
/// </summary>
public sealed class Result<T>
{
    private readonly T? _value;

    private Result(T value)
    {
        _value = value;
    }

    private Result(Error error)
    {
        Error = error;
    }

    public Error? Error { get; }

    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => Error is null;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"A failed result has no value (error: {Error.Code}).");

    // Allow use cases to directly write "return value;" or "return error;"
    public static implicit operator Result<T>(T value) => new(value);

    public static implicit operator Result<T>(Error error) => new(error);
}
