using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Public;

[ApiController]
[Route("api/public/trips")]
public sealed class PublicTripsController : ControllerBase
{
    private readonly RentalApplicationService _rentalApplicationService;

    public PublicTripsController(RentalApplicationService rentalApplicationService)
    {
        _rentalApplicationService = rentalApplicationService ?? throw new ArgumentNullException(nameof(rentalApplicationService));
    }

    [HttpGet("active/{userId:guid}")]
    [ProducesResponseType<TripViewDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public ActionResult<TripViewDto> FindActiveTrip([FromRoute] Guid userId)
    {
        TripViewDto? trip = _rentalApplicationService.FindActiveTrip(userId);

        if (trip is null)
            return NoContent();

        return Ok(trip);
    }

    [HttpGet("{tripId:guid}")]
    [ProducesResponseType<TripViewDto>(StatusCodes.Status200OK)]
    public ActionResult<TripViewDto> GetTrip([FromRoute] Guid tripId)
    {
        TripViewDto trip = _rentalApplicationService.GetTrip(tripId);

        return Ok(trip);
    }

    [HttpGet("{tripId:guid}/route")]
    [ProducesResponseType<IReadOnlyCollection<RoutePointDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<RoutePointDto>> GetRoute([FromRoute] Guid tripId)
    {
        IReadOnlyCollection<RoutePointDto> route = _rentalApplicationService.GetRoute(tripId);

        return Ok(route);
    }
}
