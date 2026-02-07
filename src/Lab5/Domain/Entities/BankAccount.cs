using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Entities;

public class BankAccount
{
    public int Balance { get; private set; }

    public Pincode Pin { get; private set; }

    public int ID { get; private set; }

    private readonly List<IOperation> _operations = new();

    public IReadOnlyCollection<IOperation> Operations => _operations.AsReadOnly();

    public BankAccount(int id, int balance, Pincode pin)
    {
        ID = id;
        Balance = balance;
        Pin = pin;
    }

    public void Deposit(int value)
    {
        int temp = Balance;
        Balance += value;
        IOperation op = new DepositOperation(temp, Balance);
        _operations.Add(op);
    }

    public void Withdraw(int value)
    {
        int temp = Balance;
        if (Balance < value)
        {
            throw new NotEnoughBalanceException();
        }
        else if (value < 0)
        {
            throw new WrongOperationException();
        }
        else
        {
            Balance -= value;
            IOperation op = new WithdrawOperation(temp, Balance);
            _operations.Add(op);
        }
    }
}