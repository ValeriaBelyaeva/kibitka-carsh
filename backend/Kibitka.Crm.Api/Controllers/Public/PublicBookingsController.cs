using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Public;

[ApiController]
[Route("api/public/bookings")]
public sealed class PublicBookingsController : ControllerBase
{
    private readonly BookingApplicationService _bookingApplicationService;

    public PublicBookingsController(BookingApplicationService bookingApplicationService)
    {
        _bookingApplicationService = bookingApplicationService ?? throw new ArgumentNullException(nameof(bookingApplicationService));
    }

    [HttpPost]
    [ProducesResponseType<BookingViewDto>(StatusCodes.Status200OK)]
    public ActionResult<BookingViewDto> CreateBooking([FromBody] CreateBookingRequest request)
    {
        BookingViewDto booking = _bookingApplicationService.CreateBooking(request);

        return Ok(booking);
    }

    [HttpGet("active/{userId:guid}")]
    [ProducesResponseType<BookingViewDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public ActionResult<BookingViewDto> FindActiveBooking([FromRoute] Guid userId)
    {
        BookingViewDto? booking = _bookingApplicationService.FindActiveBooking(userId);

        if (booking is null)
            return NoContent();

        return Ok(booking);
    }

    [HttpPost("cancel")]
    [ProducesResponseType<BookingViewDto>(StatusCodes.Status200OK)]
    public ActionResult<BookingViewDto> CancelBooking([FromBody] CancelBookingRequest request)
    {
        BookingViewDto booking = _bookingApplicationService.CancelBooking(request);

        return Ok(booking);
    }
}
