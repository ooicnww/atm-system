using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.Factories;
using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Commands;

public class CreateAdminSessionCommand
{
    private readonly ISessionRepository _sessionRepository;

    private readonly string _password;

    private readonly AdminSessionFactory _factory;

    public CreateAdminSessionCommand(ISessionRepository sessionRepository, AdminSessionFactory factory, ISystemSettings settings)
    {
        _sessionRepository = sessionRepository;
        _password = settings.AdminPassword;
        _factory = factory;
    }

    public Guid Execute(string password)
    {
        if (password != _password)
        {
            throw new WrongPasswordException();
        }

        AdminSession session = _factory.CreateSession();
        _sessionRepository.SaveSession(session);
        return session.SessionKey;
    }
}