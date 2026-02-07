using Itmo.ObjectOrientedProgramming.Lab5.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5..Factories;

public class UserSessionFactory
{
    public UserSession CreateSession(int accountId)
    {
        return new UserSession(Guid.NewGuid(), accountId);
    }
}