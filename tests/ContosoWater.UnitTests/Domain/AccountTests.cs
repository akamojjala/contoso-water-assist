using System.Security.Principal;
using ContosoWater.Domain.Accounts;

namespace ContosoWater.UnitTests.Domain;

public sealed class AccountTests
{
    private static readonly DateOnly Today = new(2026, 12, 27);

    [Theory]
    [InlineData("CW-100234", true)]
    [InlineData(" cw-100234 ", true)]
    [InlineData("CW-1002345", false)]
    [InlineData("CW-10023\n", false)]
    [InlineData("100234", false)]
    [InlineData(null, false)]
    public void An_account_number_has_one_format(string? text, bool valid) =>
        Assert.Equal(valid, AccountNumber.TryParse(text, out _));

    [Fact]
    public void A_masked_account_number_shows_only_the_last_two_digits() =>
        Assert.Equal("CW-****34", AccountNumber.Parse("CW-100234").Masked);

    [Fact]
    public void Accepts_a_believable_reading()
    {
        var account = AccountWithReading(1482);

        var result = account.SubmitReading(1501, Today);

        Assert.True(result.IsSuccess);
        Assert.Equal(1501, account.LatestReading?.CubicMetres);
        Assert.Equal(ReadingSource.Customer, account.LatestReading?.Source);
    }

    [Theory]
    [InlineData(-1, "reading.negative")]
    [InlineData(1481, "reading.too_low")]
    [InlineData(1983, "reading.too_high")]
    public void Rejects_a_reading_that_cannot_be_right(int cubicMetres, string expectedCode)
    {
        var account = AccountWithReading(1482);

        var result = account.SubmitReading(cubicMetres, Today);

        Assert.Equal(expectedCode, result.Error?.Code);
        Assert.Single(account.Readings);
    }

    [Fact]
    public void Rejects_a_second_reading_on_the_same_day()
    {
        var account = AccountWithReading(1482);
        account.SubmitReading(1500, Today);

        Assert.Equal("reading.already_today", account.SubmitReading(1501, Today).Error?.Code);
    }

    [Theory]
    [InlineData("Sharma", "ZZ1 4WA", true)]
    [InlineData(" sharma ", "zz14wa", true)]
    [InlineData("Sharma", "ZZ1 4WB", false)]
    [InlineData("Shah", "ZZ1 4WA", false)]
    [InlineData(null, null, false)]
    public void Links_only_when_the_name_and_postcode_match(string? lastName, string? postcode, bool matches) =>
        Assert.Equal(matches, AccountWithReading(1482).Matches(lastName, postcode));

    private static Account AccountWithReading(int cubicMetres) =>
        new Account(AccountNumber.Parse("CW-100234"), "Priya", "Sharma", "ZZ1 4WA", "MT-1", 86.40m, "Direct Debit", new DateOnly(2027, 4, 12), false)
            .WithReading(new MeterReading(new DateOnly(2026, 10, 3), cubicMetres, ReadingSource.Actual));
}
