using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Factories;
using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Commands;

public class CreateAccountCommand
{
    private readonly IBankAccountRepository _accountRepository;

    private readonly ISessionRepository _sessionRepository;

    private readonly BankAccountFactory _factory;

    public CreateAccountCommand(IBankAccountRepository bankAccountRepository, ISessionRepository sessionRepository, BankAccountFactory bankAccountFactory)
    {
        _accountRepository = bankAccountRepository;
        _sessionRepository = sessionRepository;
        _factory = bankAccountFactory;
    }

    public int Execute(Guid sessionKey, int balance, string pin)
    {
        ISession session = _sessionRepository.GetSession(sessionKey);
        if (session == null)
        {
            throw new UnauthorizedException();
        }

        var pincode = new Pincode(pin);
        BankAccount acc = _factory.CreateBankAccount(balance, pincode);
        _accountRepository.Create(acc);

        return acc.ID;
    }
}