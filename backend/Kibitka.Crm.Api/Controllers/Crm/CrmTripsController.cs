using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/trips")]
public sealed class CrmTripsController : ControllerBase
{
    private readonly CrmApplicationService _crmApplicationService;

    public CrmTripsController(CrmApplicationService crmApplicationService)
    {
        _crmApplicationService = crmApplicationService ?? throw new ArgumentNullException(nameof(crmApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CrmTripDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CrmTripDto>> GetTrips()
    {
        IReadOnlyCollection<CrmTripDto> trips = _crmApplicationService.GetTrips();

        return Ok(trips);
    }
}
