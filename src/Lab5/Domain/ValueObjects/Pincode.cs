using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab5.ValueObjects;

public class Pincode
{
    private readonly string _pincode = string.Empty;

    public Pincode(string value)
    {
        if (value is null || value.Length != 4)
        {
            throw new WrongPincodeException();
        }

        _pincode = value;
    }

    public bool IsMatch(string pin)
    {
        return pin == _pincode;
    }
}