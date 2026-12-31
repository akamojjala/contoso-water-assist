using ContosoWater.Domain.Common;

namespace ContosoWater.Domain.Conversations;

public enum ApprovalStatus
{
    Pending,
    Approved,
    Declined,
}

/// <summary>
/// An action the assistant wants to take and the customer hasn't agreed to yet. The arguments are stored here, on the
/// server. The browser sends back only yes or no, so nobody can approve one thing and run another.
/// </summary>
public sealed class Approval
{
    /// <summary>After this, "yes" no longer counts: the customer may have forgotten what they were agreeing to.</summary>
    public static readonly TimeSpan ValidFor = TimeSpan.FromMinutes(15);

    private Approval()
    {
    }

    public Approval(string agentRequestId, string toolName, string argumentsJson, DateTimeOffset now)
    {
        Id = Guid.CreateVersion7(now);
        AgentRequestId = agentRequestId;
        ToolName = toolName;
        ArgumentsJson = argumentsJson;
        ExpiresAt = now + ValidFor;
    }

    public Guid Id { get; private set; }

    /// <summary>The agent framework's own id for the request.</summary>
    public string AgentRequestId { get; private set; } = string.Empty;

    public string ToolName { get; private set; } = string.Empty;

    public string ArgumentsJson { get; private set; } = string.Empty;

    public ApprovalStatus Status { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? DecidedAt { get; private set; }

    internal Error? Decide(bool approved, DateTimeOffset now)
    {
        if (Status != ApprovalStatus.Pending)
        {
            return new Error("approval.already_decided", "You've already answered this request.", ErrorKind.Conflict);
        }

        if (now >= ExpiresAt)
        {
            return new Error("approval.expired", "This request has expired. Please ask again.", ErrorKind.Conflict);
        }

        Status = approved ? ApprovalStatus.Approved : ApprovalStatus.Declined;
        DecidedAt = now;
        return null;
    }
}
