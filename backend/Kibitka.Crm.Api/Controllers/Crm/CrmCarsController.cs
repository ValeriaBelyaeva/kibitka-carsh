using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/cars")]
public sealed class CrmCarsController : ControllerBase
{
    private readonly CrmApplicationService _crmApplicationService;

    public CrmCarsController(CrmApplicationService crmApplicationService)
    {
        _crmApplicationService = crmApplicationService ?? throw new ArgumentNullException(nameof(crmApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CrmCarDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CrmCarDto>> GetCars()
    {
        IReadOnlyCollection<CrmCarDto> cars = _crmApplicationService.GetCars();

        return Ok(cars);
    }

    [HttpPut("status")]
    [ProducesResponseType<CrmCarDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmCarDto> UpdateStatus([FromBody] UpdateCarStatusRequest request)
    {
        CrmCarDto car = _crmApplicationService.UpdateCarStatus(request);

        return Ok(car);
    }
}
