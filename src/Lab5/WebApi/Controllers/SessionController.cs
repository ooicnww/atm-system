using Itmo.ObjectOrientedProgramming.Lab5.Commands;
using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.DtoIn;

namespace Itmo.ObjectOrientedProgramming.Lab5.Controllers;

[ApiController]
[Route("api/session")]
public class SessionController : ControllerBase
{
    private readonly CreateUserSessionCommand _createUserSession;
    private readonly CreateAdminSessionCommand _createAdminSession;

    public SessionController(
        CreateUserSessionCommand createUserSession,
        CreateAdminSessionCommand createAdminSession)
    {
        _createUserSession = createUserSession;
        _createAdminSession = createAdminSession;
    }

    [HttpPost("user")]
    public ActionResult<Guid> CreateUserSession(CreateUserSessionDto dto)
    {
        try
        {
            Guid sessionKey = _createUserSession.Execute(dto.Id, dto.Pincode);
            return Ok(sessionKey);
        }
        catch (WrongPincodeException)
        {
            return Unauthorized();
        }
        catch (AccountNotFoundException)
        {
            return BadRequest();
        }
    }

    [HttpPost("admin")]
    public ActionResult<Guid> CreateAdminSession(CreateAdminSessionDto dto)
    {
        try
        {
            Guid sessionKey = _createAdminSession.Execute(dto.Password);
            return Ok(sessionKey);
        }
        catch (WrongPasswordException)
        {
            return Unauthorized();
        }
    }
}
