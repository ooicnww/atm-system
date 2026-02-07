namespace Itmo.ObjectOrientedProgramming.Lab5.DtoIn;

public class CreateUserSessionDto
{
    public int Id { get; init; }

    public string Pincode { get; init; } = string.Empty;
}