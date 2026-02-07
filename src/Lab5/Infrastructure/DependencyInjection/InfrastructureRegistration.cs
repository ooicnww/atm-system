using Itmo.ObjectOrientedProgramming.Lab5.Commands;
using Itmo.ObjectOrientedProgramming.Lab5.Factories;
using Itmo.ObjectOrientedProgramming.Lab5.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab5.Factories;
using Itmo.ObjectOrientedProgramming.Lab5.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.SystemSettings;

namespace Itmo.ObjectOrientedProgramming.Lab5.DependencyInjection;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IBankAccountRepository, InMemoryBankAccountRepository>();
        services.AddSingleton<ISessionRepository, InMemorySessionRepository>();

        services.AddSingleton<BankAccountFactory>();

        services.AddSingleton<UserSessionFactory>();
        services.AddSingleton<AdminSessionFactory>();

        services.AddTransient<CreateAccountCommand>();
        services.AddTransient<CreateUserSessionCommand>();
        services.AddTransient<CreateAdminSessionCommand>();
        services.AddTransient<DepositCommand>();
        services.AddTransient<WithdrawCommand>();
        services.AddTransient<GetOperationsHistoryCommand>();

        services.AddSingleton<ISystemSettings>(
        new SystemSetting
        {
            AdminPassword = "1234",
        });

        return services;
    }
}
