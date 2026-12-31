using ContosoWater.Domain.Accounts;
using ContosoWater.Domain.Claims;
using ContosoWater.Domain.Common;

namespace ContosoWater.UnitTests.Domain;

public sealed class LeakAllowanceClaimTests
{
    private static readonly AccountNumber Account = AccountNumber.Parse("CW-100234");
    private static readonly DateTimeOffset Now = new(2026, 12, 27, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly RepairedOn = new(2026, 12, 10);

    [Fact]
    public void A_valid_claim_goes_to_an_adviser()
    {
        var result = Submit(RepairedOn, " INV-2041 ");

        Assert.True(result.IsSuccess);
        Assert.Equal(ClaimStatus.Submitted, result.Value.Status);
        Assert.Equal("INV-2041", result.Value.EvidenceReference);
        Assert.Matches("^LAR-[0-9A-F]{8}$", result.Value.Reference);
    }

    [Theory]
    [InlineData("2026-12-28", "claim.repair_in_future")]
    [InlineData("2026-09-26", "claim.too_late")]
    [InlineData("2026-09-27", null)] // exactly three months is still in time
    public void Checks_when_the_leak_was_repaired(string repairedOn, string? expectedCode) =>
        Assert.Equal(expectedCode, Submit(DateOnly.Parse(repairedOn, null), "INV-1").Error?.Code);

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Needs_evidence_of_the_repair(string? evidence) =>
        Assert.Equal("claim.evidence_missing", Submit(RepairedOn, evidence).Error?.Code);

    [Fact]
    public void Allows_one_claim_every_five_years()
    {
        var fourYearsAgo = Submit(new DateOnly(2022, 11, 1), "INV-1", now: Now.AddYears(-4)).Value;
        var sixYearsAgo = Submit(new DateOnly(2020, 11, 1), "INV-1", now: Now.AddYears(-6)).Value;

        Assert.Equal("claim.already_claimed", Submit(RepairedOn, "INV-2", fourYearsAgo).Error?.Code);
        Assert.True(Submit(RepairedOn, "INV-2", sixYearsAgo).IsSuccess);
    }

    [Fact]
    public void Uses_the_uk_date_rather_than_the_server_date()
    {
        // 23:30 UTC on 30 June is already 1 July in London, so a repair dated 1 July isn't in the future.
        var lateEvening = new DateTimeOffset(2026, 6, 30, 23, 30, 0, TimeSpan.Zero);

        Assert.True(Submit(new DateOnly(2026, 7, 1), "INV-1", now: lateEvening).IsSuccess);
    }

    private static Result<LeakAllowanceClaim> Submit(DateOnly repairedOn, string? evidence, LeakAllowanceClaim? previous = null, DateTimeOffset? now = null) =>
        LeakAllowanceClaim.Submit(Account, repairedOn, evidence, "key", previous, now ?? Now);
}
