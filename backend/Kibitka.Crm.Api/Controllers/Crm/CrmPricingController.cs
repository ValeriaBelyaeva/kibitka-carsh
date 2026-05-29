using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/pricing")]
public sealed class CrmPricingController : ControllerBase
{
    private readonly CrmApplicationService _crmApplicationService;

    public CrmPricingController(CrmApplicationService crmApplicationService)
    {
        _crmApplicationService = crmApplicationService ?? throw new ArgumentNullException(nameof(crmApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<CrmPricingDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmPricingDto> GetPricing()
    {
        CrmPricingDto pricing = _crmApplicationService.GetPricing();

        return Ok(pricing);
    }

    [HttpPut]
    [ProducesResponseType<CrmPricingDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmPricingDto> UpdatePricing([FromBody] UpdatePricingRequest request)
    {
        CrmPricingDto pricing = _crmApplicationService.UpdatePricing(request);

        return Ok(pricing);
    }
}
