using ContosoWater.Domain.Accounts;
using ContosoWater.Domain.Common;

namespace ContosoWater.Domain.Conversations;

/// <summary>
/// One customer's chat with the assistant. It lives in the database, so any copy of the API can pick up the next
/// message, and a restart loses nothing.
/// </summary>
public sealed class Conversation
{
    /// <summary>Longer than any answer takes. If a server dies mid-answer, the conversation frees itself after this.</summary>
    public static readonly TimeSpan TurnLease = TimeSpan.FromMinutes(2);

    private readonly List<Approval> _approvals = [];

    private Conversation()
    {
    }

    public Guid Id { get; private set; }

    public string UserId { get; private set; } = string.Empty;

    public AccountNumber Account { get; private set; }

    /// <summary>The agent framework's saved state: message history and tool results, as JSON.</summary>
    public string? AgentState { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset LastActivityAt { get; private set; }

    public DateTimeOffset? BusyUntil { get; private set; }

    /// <summary>Goes up on every save. Two servers can't both save the same version, so only one wins.</summary>
    public int Version { get; private set; }

    public IReadOnlyList<Approval> Approvals => _approvals;

    public static Conversation Start(string userId, AccountNumber account, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(now),
        UserId = userId,
        Account = account,
        StartedAt = now,
        LastActivityAt = now,
    };

    /// <summary>Takes the conversation for one turn. A second message has to wait until the first is answered.</summary>
    public Error? BeginTurn(DateTimeOffset now)
    {
        if (BusyUntil is { } until && until > now)
        {
            return new Error("conversation.busy", "I'm still working on your last message.", ErrorKind.Conflict);
        }

        BusyUntil = now + TurnLease;
        LastActivityAt = now;
        return null;
    }

    public void CompleteTurn(string agentState, IEnumerable<Approval> newApprovals, DateTimeOffset now)
    {
        AgentState = agentState;
        _approvals.AddRange(newApprovals);
        BusyUntil = null;
        LastActivityAt = now;
    }

    /// <summary>The answer failed. Free the conversation so the customer can try again straight away.</summary>
    public void AbandonTurn() => BusyUntil = null;

    public Result<Approval> Decide(Guid approvalId, bool approved, DateTimeOffset now)
    {
        var approval = _approvals.Find(a => a.Id == approvalId);
        if (approval is null)
        {
            return new Error("approval.not_found", "We couldn't find that request.", ErrorKind.NotFound);
        }

        return approval.Decide(approved, now) is { } error ? error : approval;
    }
}
