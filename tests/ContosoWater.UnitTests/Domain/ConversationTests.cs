using ContosoWater.Domain.Accounts;
using ContosoWater.Domain.Conversations;

namespace ContosoWater.UnitTests.Domain;

public sealed class ConversationTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 27, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Answers_one_message_at_a_time()
    {
        var conversation = NewConversation();

        Assert.Null(conversation.BeginTurn(Now));
        Assert.Equal("conversation.busy", conversation.BeginTurn(Now.AddSeconds(5))?.Code);
    }

    [Fact]
    public void Frees_itself_if_a_server_dies_while_answering()
    {
        var conversation = NewConversation();
        conversation.BeginTurn(Now);

        Assert.Null(conversation.BeginTurn(Now + Conversation.TurnLease));
    }

    [Fact]
    public void An_approval_can_be_used_once()
    {
        var (conversation, approval) = WaitingForApproval();

        Assert.True(conversation.Decide(approval.Id, approved: true, Now.AddMinutes(1)).IsSuccess);
        Assert.Equal("approval.already_decided", conversation.Decide(approval.Id, approved: true, Now.AddMinutes(1)).Error?.Code);
        Assert.Equal(ApprovalStatus.Approved, approval.Status);
    }

    [Fact]
    public void An_approval_expires()
    {
        var (conversation, approval) = WaitingForApproval();

        Assert.Equal("approval.expired", conversation.Decide(approval.Id, approved: true, Now + Approval.ValidFor).Error?.Code);
        Assert.Equal(ApprovalStatus.Pending, approval.Status);
    }

    [Fact]
    public void An_unknown_approval_is_refused() =>
        Assert.Equal("approval.not_found", NewConversation().Decide(Guid.NewGuid(), approved: true, Now).Error?.Code);

    private static Conversation NewConversation() => Conversation.Start("user-1", AccountNumber.Parse("CW-100234"), Now);

    private static (Conversation Conversation, Approval Approval) WaitingForApproval()
    {
        var conversation = NewConversation();
        var approval = new Approval("request-1", "submit_leak_allowance_claim", "{}", Now);
        conversation.BeginTurn(Now);
        conversation.CompleteTurn("{}", [approval], Now);
        return (conversation, approval);
    }
}
