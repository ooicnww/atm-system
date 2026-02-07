using Itmo.ObjectOrientedProgramming.Lab5.Commands;
using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class OperationsTests
{
    [Fact]
    public void Deposit_WithEnoughBalance_UpdatesBalance()
    {
        IBankAccountRepository accountRepository = Substitute.For<IBankAccountRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();

        var account = new BankAccount(1, 100, new Pincode("1111"));
        var session = new UserSession(Guid.NewGuid(), 1);

        sessionRepository.GetSession(session.SessionKey).Returns(session);
        accountRepository.GetByID(1).Returns(account);

        var command = new DepositCommand(accountRepository, sessionRepository);

        command.Execute(session.SessionKey, 50);

        Assert.Equal(150, account.Balance);
        accountRepository.Received(1).Save(account);
    }

    [Fact]
    public void Withdraw_WithEnoughBalance_UpdatesBalance()
    {
        IBankAccountRepository accountRepository = Substitute.For<IBankAccountRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();

        var account = new BankAccount(1, 200, new Pincode("1111"));
        var session = new UserSession(Guid.NewGuid(), 1);

        sessionRepository.GetSession(session.SessionKey).Returns(session);
        accountRepository.GetByID(1).Returns(account);

        var command = new WithdrawCommand(accountRepository, sessionRepository);

        command.Execute(session.SessionKey, 50);

        Assert.Equal(150, account.Balance);
        accountRepository.Received(1).Save(account);
    }

    [Fact]
    public void Withdraw_WithInsufficientBalance_ThrowsException()
    {
        IBankAccountRepository accountRepository = Substitute.For<IBankAccountRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();

        var account = new BankAccount(1, 30, new Pincode("1111"));
        var session = new UserSession(Guid.NewGuid(), 1);

        sessionRepository.GetSession(session.SessionKey).Returns(session);
        accountRepository.GetByID(1).Returns(account);

        var command = new WithdrawCommand(accountRepository, sessionRepository);

        Assert.Throws<NotEnoughBalanceException>(() =>
            command.Execute(session.SessionKey, 50));

        accountRepository.DidNotReceive().Save(Arg.Any<BankAccount>());
    }
}