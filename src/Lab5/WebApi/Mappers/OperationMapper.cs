using Itmo.ObjectOrientedProgramming.Lab5.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.DtoOut;

namespace Itmo.ObjectOrientedProgramming.Lab5.WebApi.Mappers;

public class OperationMapper
{
    public OperationDto Map(IOperation operation)
    {
        if (operation is DepositOperation deposit)
        {
            return new OperationDto
            {
                Type = "Deposit",
                BalanceBefore = deposit.BalanceBefore,
                BalanceAfter = deposit.BalanceAfter,
            };
        }

        if (operation is WithdrawOperation withdraw)
        {
            return new OperationDto
            {
                Type = "Withdraw",
                BalanceBefore = withdraw.BalanceBefore,
                BalanceAfter = withdraw.BalanceAfter,
            };
        }

        throw new InvalidOperationException();
    }
}
