namespace Itmo.ObjectOrientedProgramming.Lab5.Sessions;

public class AdminSession : ISession
{
    public Guid SessionKey { get; }

    public AdminSession(Guid key)
    {
        SessionKey = key;
    }
}