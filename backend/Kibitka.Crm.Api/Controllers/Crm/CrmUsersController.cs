using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/users")]
public sealed class CrmUsersController : ControllerBase
{
    private readonly CrmApplicationService _crmApplicationService;

    public CrmUsersController(CrmApplicationService crmApplicationService)
    {
        _crmApplicationService = crmApplicationService ?? throw new ArgumentNullException(nameof(crmApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CrmUserDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CrmUserDto>> GetUsers()
    {
        IReadOnlyCollection<CrmUserDto> users = _crmApplicationService.GetUsers();

        return Ok(users);
    }
}
