using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Public;

[ApiController]
[Route("api/public/rentals")]
public sealed class PublicRentalsController : ControllerBase
{
    private readonly RentalApplicationService _rentalApplicationService;

    public PublicRentalsController(RentalApplicationService rentalApplicationService)
    {
        _rentalApplicationService = rentalApplicationService ?? throw new ArgumentNullException(nameof(rentalApplicationService));
    }

    [HttpPost("start")]
    [ProducesResponseType<RentalStartResultDto>(StatusCodes.Status200OK)]
    public ActionResult<RentalStartResultDto> Start([FromBody] StartRentalRequest request)
    {
        RentalStartResultDto result = _rentalApplicationService.StartRental(request);

        return Ok(result);
    }

    [HttpPost("finish")]
    [ProducesResponseType<RentalFinishResultDto>(StatusCodes.Status200OK)]
    public ActionResult<RentalFinishResultDto> Finish([FromBody] FinishRentalRequest request)
    {
        RentalFinishResultDto result = _rentalApplicationService.FinishRental(request);

        return Ok(result);
    }

    [HttpPost("checkpoints")]
    [ProducesResponseType<TripViewDto>(StatusCodes.Status200OK)]
    public ActionResult<TripViewDto> AddCheckpoint([FromBody] AddRouteCheckpointRequest request)
    {
        TripViewDto trip = _rentalApplicationService.AddRouteCheckpoint(request);

        return Ok(trip);
    }
}
