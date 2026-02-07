using Itmo.ObjectOrientedProgramming.Lab5.Commands;
using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.DtoIn;

namespace Itmo.ObjectOrientedProgramming.Lab5.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly CreateAccountCommand _createAccount;

    public AccountController(CreateAccountCommand createAccount)
    {
        _createAccount = createAccount;
    }

    [HttpPost("create")]
    public ActionResult<int> CreateAccount(CreateAccountDto dto)
    {
        try
        {
            int accountId = _createAccount.Execute(dto.SessionKey, dto.Balance, dto.Pin);
            return Ok(accountId);
        }
        catch (UnauthorizedException)
        {
            return Unauthorized();
        }
    }
}
