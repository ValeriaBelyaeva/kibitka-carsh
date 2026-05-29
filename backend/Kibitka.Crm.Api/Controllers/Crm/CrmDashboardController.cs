using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/dashboard")]
public sealed class CrmDashboardController : ControllerBase
{
    private readonly CrmApplicationService _crmApplicationService;

    public CrmDashboardController(CrmApplicationService crmApplicationService)
    {
        _crmApplicationService = crmApplicationService ?? throw new ArgumentNullException(nameof(crmApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<CrmDashboardDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmDashboardDto> GetDashboard()
    {
        CrmDashboardDto dashboard = _crmApplicationService.GetDashboard();

        return Ok(dashboard);
    }
}
