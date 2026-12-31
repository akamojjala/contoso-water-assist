using ContosoWater.Domain.Common;

namespace ContosoWater.Domain.Claims;

/// <summary>
/// The leak allowance rules from the published policy, as code. The model can explain the policy, but it never decides
/// whether a claim meets it.
/// </summary>
public static class LeakAllowanceRules
{
    public const int MonthsToApply = 3;
    public const int YearsBetweenAllowances = 5;
    public const int LongestEvidenceReference = 64;

    /// <summary>Returns the first rule the claim breaks, or null when it can go to an adviser.</summary>
    public static Error? Check(DateOnly repairedOn, DateOnly today, DateOnly? previousClaimOn = null)
    {
        if (repairedOn > today)
        {
            return new Error("claim.repair_in_future", "The repair date can't be in the future. The leak has to be fixed before you apply.");
        }

        if (repairedOn.AddMonths(MonthsToApply) < today)
        {
            return new Error("claim.too_late", $"You need to apply within {MonthsToApply} months of the repair, and this one was on {repairedOn:d MMMM yyyy}.");
        }

        if (previousClaimOn is { } previous && previous.AddYears(YearsBetweenAllowances) > today)
        {
            return new Error("claim.already_claimed", $"Each property can have one leak allowance every {YearsBetweenAllowances} years. The last claim was on {previous:d MMMM yyyy}.");
        }

        return null;
    }
}
