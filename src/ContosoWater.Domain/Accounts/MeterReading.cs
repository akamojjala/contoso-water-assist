namespace ContosoWater.Domain.Accounts;

public enum ReadingSource
{
    /// <summary>Taken by a meter reader or a smart meter.</summary>
    Actual,
    Customer,
    Estimated,
}

public sealed record MeterReading(DateOnly ReadOn, int CubicMetres, ReadingSource Source);
