using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/bookings")]
public sealed class CrmBookingsController : ControllerBase
{
    private readonly BookingApplicationService _bookingApplicationService;

    public CrmBookingsController(BookingApplicationService bookingApplicationService)
    {
        _bookingApplicationService = bookingApplicationService ?? throw new ArgumentNullException(nameof(bookingApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CrmBookingDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CrmBookingDto>> GetBookings()
    {
        IReadOnlyCollection<CrmBookingDto> bookings = _bookingApplicationService.GetBookings();

        return Ok(bookings);
    }
}
