using Itmo.ObjectOrientedProgramming.Lab5.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Factories;

public class AdminSessionFactory
{
    public AdminSession CreateSession()
    {
        return new AdminSession(Guid.NewGuid());
    }
}