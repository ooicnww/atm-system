using Itmo.ObjectOrientedProgramming.Lab5.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Interfaces;

public interface ISessionRepository
{
    void SaveSession(ISession session);

    ISession GetSession(Guid sessionKey);
}