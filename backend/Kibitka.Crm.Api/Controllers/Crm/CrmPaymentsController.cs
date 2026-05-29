using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/payments")]
public sealed class CrmPaymentsController : ControllerBase
{
    private readonly PaymentsApplicationService _paymentsApplicationService;

    public CrmPaymentsController(PaymentsApplicationService paymentsApplicationService)
    {
        _paymentsApplicationService = paymentsApplicationService ?? throw new ArgumentNullException(nameof(paymentsApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CrmPaymentDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CrmPaymentDto>> GetPayments()
    {
        IReadOnlyCollection<CrmPaymentDto> payments = _paymentsApplicationService.GetPayments();

        return Ok(payments);
    }

    [HttpGet("{paymentId:guid}")]
    [ProducesResponseType<CrmPaymentDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmPaymentDto> GetPayment([FromRoute] Guid paymentId)
    {
        CrmPaymentDto payment = _paymentsApplicationService.GetPayment(paymentId);

        return Ok(payment);
    }
}
