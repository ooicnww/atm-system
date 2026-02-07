using Itmo.ObjectOrientedProgramming.Lab5.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Interfaces;

public interface IBankAccountRepository
{
    BankAccount? GetByID(int id);

    void Create(BankAccount account);

    void Save(BankAccount account);
}