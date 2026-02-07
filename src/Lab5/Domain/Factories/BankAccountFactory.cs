using Itmo.ObjectOrientedProgramming.Lab5.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Factories;

public class BankAccountFactory
{
    private int _nextId = 1;

    public BankAccount CreateBankAccount(int balance, Pincode pin)
    {
        var account = new BankAccount(_nextId, balance, pin);
        _nextId++;
        return account;
    }
}