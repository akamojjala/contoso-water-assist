using System.Diagnostics.CodeAnalysis;

namespace ContosoWater.Domain.Common;

/// <summary>What went wrong, in terms a caller can act on.</summary>
public enum ErrorKind
{
    /// <summary>A business rule said no. The customer can usually fix it.</summary>
    Rule,
    NotFound,
    Forbidden,

    /// <summary>Someone, or another tab, got there first.</summary>
    Conflict,

    /// <summary>A usage limit was reached. Try again later.</summary>
    LimitReached,
}

/// <summary>An expected failure. The message is written for the customer.</summary>
public sealed record Error(string Code, string Message, ErrorKind Kind = ErrorKind.Rule)
{
    /// <summary>For limits: how long until it's worth trying again.</summary>
    public TimeSpan? RetryAfter { get; init; }
}

/// <summary>
/// Either a value or an <see cref="Common.Error"/>. We use it for failures we expect, such as a reading that is too
/// low. Failures we don't expect, such as a lost database, stay exceptions.
/// </summary>
public sealed class Result<T>
{
    private readonly T? _value;

    private Result(T? value, Error? error)
    {
        _value = value;
        Error = error;
    }

    public Error? Error { get; }

    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => Error is null;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"The operation failed, so there is no value: {Error.Code}.");

#pragma warning disable CA2225 // The conversions are the point: a method can return a value or an error directly.
    public static implicit operator Result<T>(T value) => new(value, null);

    public static implicit operator Result<T>(Error error) => new(default, error);
#pragma warning restore CA2225
}
