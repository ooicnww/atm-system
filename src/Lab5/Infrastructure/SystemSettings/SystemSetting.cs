using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab5.SystemSettings;

public class SystemSetting : ISystemSettings
{
    public required string AdminPassword { get; set; }
}
