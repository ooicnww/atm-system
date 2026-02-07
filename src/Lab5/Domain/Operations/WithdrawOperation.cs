namespace Itmo.ObjectOrientedProgramming.Lab5.Operations;

public class WithdrawOperation : IOperation
{
    public int BalanceBefore { get; private set; }

    public int BalanceAfter { get; private set; }

    public WithdrawOperation(int before, int after)
    {
        BalanceBefore = before;
        BalanceAfter = after;
    }
}