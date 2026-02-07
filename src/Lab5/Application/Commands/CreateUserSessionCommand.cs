using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.Factories;
using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Commands;

public class CreateUserSessionCommand
{
    private readonly IBankAccountRepository _accountRepository;

    private readonly ISessionRepository _sessionRepository;

    private readonly UserSessionFactory _userFactory;

    public CreateUserSessionCommand(IBankAccountRepository accountRepository, ISessionRepository sessionRepository, UserSessionFactory userFactory)
    {
        _accountRepository = accountRepository;
        _sessionRepository = sessionRepository;
        _userFactory = userFactory;
    }

    public Guid Execute(int id, string pincode)
    {
        BankAccount? account = _accountRepository.GetByID(id);

        if (account == null)
        {
            throw new AccountNotFoundException();
        }

        if (!account.Pin.IsMatch(pincode))
        {
            throw new WrongPincodeException();
        }

        UserSession session = _userFactory.CreateSession(id);
        _sessionRepository.SaveSession(session);
        return session.SessionKey;
    }
}