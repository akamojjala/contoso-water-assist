using ContosoWater.Domain.Common;

namespace ContosoWater.Domain.Accounts;

/// <summary>A household account. It protects its own rules: nobody outside can add a reading that breaks them.</summary>
public sealed class Account
{
    /// <summary>Well above a year of heavy use. A bigger jump is usually a typing mistake or a leak.</summary>
    public const int LargestBelievableIncrease = 500;

    private readonly List<MeterReading> _readings = [];

    private Account()
    {
    }

    public Account(
        AccountNumber number,
        string firstName,
        string lastName,
        string postcode,
        string tariffCode,
        decimal balanceGbp,
        string paymentMethod,
        DateOnly nextBillOn,
        bool onPriorityServicesRegister)
    {
        Number = number;
        FirstName = firstName;
        LastName = lastName;
        Postcode = postcode;
        TariffCode = tariffCode;
        BalanceGbp = balanceGbp;
        PaymentMethod = paymentMethod;
        NextBillOn = nextBillOn;
        OnPriorityServicesRegister = onPriorityServicesRegister;
    }

    public AccountNumber Number { get; private set; }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string Postcode { get; private set; } = string.Empty;

    public string TariffCode { get; private set; } = string.Empty;

    /// <summary>Positive means the customer owes money. Negative means the account is in credit.</summary>
    public decimal BalanceGbp { get; private set; }

    public string PaymentMethod { get; private set; } = string.Empty;

    public DateOnly NextBillOn { get; private set; }

    public bool OnPriorityServicesRegister { get; private set; }

    public IReadOnlyList<MeterReading> Readings => _readings;

    public MeterReading? LatestReading => _readings.MaxBy(r => (r.ReadOn, r.CubicMetres));

    /// <summary>Records a reading taken by us, or an estimate. Customer readings go through <see cref="SubmitReading"/>.</summary>
    public Account WithReading(MeterReading reading)
    {
        _readings.Add(reading);
        return this;
    }

    public Result<MeterReading> SubmitReading(int cubicMetres, DateOnly today)
    {
        if (cubicMetres < 0)
        {
            return new Error("reading.negative", "A meter reading can't be less than zero.");
        }

        if (LatestReading is { } last)
        {
            if (cubicMetres < last.CubicMetres)
            {
                return new Error("reading.too_low", $"That's lower than your last reading of {last.CubicMetres} m³. Please check the meter and try again.");
            }

            if (cubicMetres - last.CubicMetres > LargestBelievableIncrease)
            {
                return new Error("reading.too_high", $"That's much higher than your last reading of {last.CubicMetres} m³. Please check it. If it's right, you may have a leak, so contact an adviser.");
            }

            if (last.ReadOn == today && last.Source == ReadingSource.Customer)
            {
                return new Error("reading.already_today", "You've already sent a reading today.", ErrorKind.Conflict);
            }
        }

        var reading = new MeterReading(today, cubicMetres, ReadingSource.Customer);
        _readings.Add(reading);
        return reading;
    }

    /// <summary>The check behind linking a sign-in to an account: things on a bill that a stranger wouldn't know.</summary>
    public bool Matches(string? lastName, string? postcode) =>
        string.Equals(LastName, lastName?.Trim(), StringComparison.OrdinalIgnoreCase)
        && string.Equals(WithoutSpaces(Postcode), WithoutSpaces(postcode), StringComparison.OrdinalIgnoreCase);

    private static string WithoutSpaces(string? text) => (text ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal);
}
