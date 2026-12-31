using System.Security.Cryptography;
using ContosoWater.Domain.Accounts;
using ContosoWater.Domain.Common;

namespace ContosoWater.Domain.Claims;

public enum ClaimStatus
{
    Submitted,
    Approved,
    Rejected,
}

/// <summary>A request for a leak allowance. It always goes to an adviser: the assistant can submit it, not approve it.</summary>
public sealed class LeakAllowanceClaim
{
    private LeakAllowanceClaim()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>What the customer quotes on the phone, such as LAR-7F3A09C2.</summary>
    public string Reference { get; private set; } = string.Empty;

    public AccountNumber Account { get; private set; }

    public DateOnly RepairedOn { get; private set; }

    public string EvidenceReference { get; private set; } = string.Empty;

    public ClaimStatus Status { get; private set; }

    /// <summary>The same key always means the same claim, so a retry can't create a second one.</summary>
    public string IdempotencyKey { get; private set; } = string.Empty;

    public DateTimeOffset SubmittedAt { get; private set; }

    public static Result<LeakAllowanceClaim> Submit(
        AccountNumber account,
        DateOnly repairedOn,
        string? evidenceReference,
        string idempotencyKey,
        LeakAllowanceClaim? previous,
        DateTimeOffset now)
    {
        var evidence = evidenceReference?.Trim() ?? string.Empty;
        if (evidence.Length is 0 or > LeakAllowanceRules.LongestEvidenceReference)
        {
            return new Error("claim.evidence_missing", $"Please give the invoice or receipt number for the repair, up to {LeakAllowanceRules.LongestEvidenceReference} characters.");
        }

        // A rejected claim doesn't use up the allowance.
        DateOnly? previousOn = previous is { Status: not ClaimStatus.Rejected } ? UkCalendar.DateAt(previous.SubmittedAt) : null;
        if (LeakAllowanceRules.Check(repairedOn, UkCalendar.DateAt(now), previousOn) is { } broken)
        {
            return broken;
        }

        return new LeakAllowanceClaim
        {
            Id = Guid.CreateVersion7(now),
            Reference = $"LAR-{RandomNumberGenerator.GetHexString(8)}",
            Account = account,
            RepairedOn = repairedOn,
            EvidenceReference = evidence,
            Status = ClaimStatus.Submitted,
            IdempotencyKey = idempotencyKey,
            SubmittedAt = now,
        };
    }
}
