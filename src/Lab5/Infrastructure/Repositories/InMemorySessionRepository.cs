using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Repositories;

public class InMemorySessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, ISession> _sessions = new();

    public void SaveSession(ISession session)
    {
        _sessions[session.SessionKey] = session;
    }

    public ISession GetSession(Guid sessionKey)
    {
        return _sessions[sessionKey];
    }
}
