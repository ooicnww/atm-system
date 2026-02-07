using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Commands;

public class DepositCommand
{
    private readonly IBankAccountRepository _accountRepository;

    private readonly ISessionRepository _sessionRepository;

    public DepositCommand(IBankAccountRepository accountRepository, ISessionRepository sessionRepository)
    {
        _accountRepository = accountRepository;
        _sessionRepository = sessionRepository;
    }

    public void Execute(Guid sessionKey, int value)
    {
        ISession session = _sessionRepository.GetSession(sessionKey);
        if (session is not UserSession userSession)
        {
            throw new UnauthorizedException();
        }

        int id = userSession.AccountID;
        BankAccount? account = _accountRepository.GetByID(id);

        if (account == null)
        {
            throw new AccountNotFoundException();
        }

        account.Deposit(value);
        _accountRepository.Save(account);
    }
}