using Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;
using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab5.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.DtoIn;
using Itmo.ObjectOrientedProgramming.Lab5.DtoOut;
using Itmo.ObjectOrientedProgramming.Lab5.Mappers;

namespace Itmo.ObjectOrientedProgramming.Lab5.Controllers;

[ApiController]
[Route("api/operation")]
public class OperationController : ControllerBase
{
    private readonly DepositCommand _deposit;
    private readonly WithdrawCommand _withdraw;
    private readonly GetOperationsHistoryCommand _getHistory;
    private readonly OperationMapper _mapper;

    public OperationController(DepositCommand deposit, WithdrawCommand withdraw, GetOperationsHistoryCommand getHistory, OperationMapper mapper)
    {
        _deposit = deposit;
        _withdraw = withdraw;
        _getHistory = getHistory;
        _mapper = mapper;
    }

    [HttpPost("deposit")]
    public IActionResult Deposit(DepositDto dto)
    {
        try
        {
            _deposit.Execute(dto.SessionKey, dto.Value);
            return Ok();
        }
        catch (UnauthorizedException)
        {
            return Unauthorized();
        }
        catch (AccountNotFoundException)
        {
            return BadRequest();
        }
    }

    [HttpPost("withdraw")]
    public IActionResult Withdraw(WithdrawDto dto)
    {
        try
        {
            _withdraw.Execute(dto.SessionKey, dto.Value);
            return Ok();
        }
        catch (UnauthorizedException)
        {
            return Unauthorized();
        }
        catch (AccountNotFoundException)
        {
            return BadRequest();
        }
        catch (NotEnoughBalanceException)
        {
            return BadRequest();
        }
    }

    [HttpPost("history")]
    public ActionResult<OperationsListDto> GetHistory(GetOperationsHistoryDto dto)
    {
        try
        {
            IReadOnlyCollection<IOperation> operations = _getHistory.Execute(dto.SessionKey);
            var result = new OperationsListDto
            {
                Operations = operations.Select(op => _mapper.Map(op)).ToArray(),
            };

            return Ok(result);
        }
        catch (UnauthorizedException)
        {
            return Unauthorized();
        }
        catch (AccountNotFoundException)
        {
            return BadRequest();
        }
    }
}
