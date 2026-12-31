namespace ContosoWater.Domain.Accounts;

/// <summary>
/// Connects a sign-in to an account. The identity provider tells us who someone is. This record, in our own database,
/// says which account they may see. We never take the account number from a request.
/// </summary>
public sealed class AccountLink
{
    private AccountLink()
    {
    }

    public AccountLink(string userId, AccountNumber account, DateTimeOffset linkedAt)
    {
        UserId = userId;
        Account = account;
        LinkedAt = linkedAt;
    }

    public string UserId { get; private set; } = string.Empty;

    public AccountNumber Account { get; private set; }

    public DateTimeOffset LinkedAt { get; private set; }
}
