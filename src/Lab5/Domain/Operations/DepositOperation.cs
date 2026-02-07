namespace Itmo.ObjectOrientedProgramming.Lab5.Operations;

public class DepositOperation : IOperation
{
    public int BalanceBefore { get; private set; }

    public int BalanceAfter { get; private set; }

    public DepositOperation(int before, int after)
    {
        BalanceBefore = before;
        BalanceAfter = after;
    }
}