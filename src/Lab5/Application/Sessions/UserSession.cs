namespace Itmo.ObjectOrientedProgramming.Lab5.Sessions;

public class UserSession : ISession
{
    public Guid SessionKey { get; }

    public int AccountID { get; }

    public UserSession(Guid key, int accountID)
    {
        SessionKey = key;
        AccountID = accountID;
    }
}