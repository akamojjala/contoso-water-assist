using System.Text.RegularExpressions;

namespace ContosoWater.Domain.Accounts;

/// <summary>
/// An account number such as CW-100234. A type of its own, so a postcode or a user id can never be passed by mistake.
/// </summary>
public readonly partial record struct AccountNumber
{
    private AccountNumber(string value) => Value = value;

    public string Value { get; }

    /// <summary>Safe for logs and audit records: CW-****34.</summary>
    public string Masked => $"CW-****{Value[^2..]}";

    public static bool TryParse(string? text, out AccountNumber number)
    {
        var candidate = text?.Trim().ToUpperInvariant() ?? string.Empty;
        var valid = Pattern().IsMatch(candidate);
        number = valid ? new AccountNumber(candidate) : default;
        return valid;
    }

    public static AccountNumber Parse(string text) =>
        TryParse(text, out var number) ? number : throw new FormatException("An account number looks like CW-100234.");

    public override string ToString() => Value;

    [GeneratedRegex(@"^CW-\d{6}\z")]
    private static partial Regex Pattern();
}
