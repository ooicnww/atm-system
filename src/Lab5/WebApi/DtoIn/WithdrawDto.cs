namespace Itmo.ObjectOrientedProgramming.Lab5.DtoIn;

public class WithdrawDto
{
    public Guid SessionKey { get; init; }

    public int Value { get; init; }
}