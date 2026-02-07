using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Repositories;

public class InMemoryBankAccountRepository : IBankAccountRepository
{
    private readonly Dictionary<int, BankAccount> _accounts = new();

    public BankAccount? GetByID(int id)
    {
        return _accounts.TryGetValue(id, out BankAccount? account) ? account : null;
    }

    public void Create(BankAccount account)
    {
        _accounts.Add(account.ID, account);
    }

    public void Save(BankAccount account)
    {
        _accounts[account.ID] = account;
    }
}