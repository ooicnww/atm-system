namespace Itmo.ObjectOrientedProgramming.Lab5.DtoIn;

public class CreateAccountDto
{
    public Guid SessionKey { get; init; }

    public int Balance { get; init; }

    public string Pin { get; init; } = string.Empty;
}