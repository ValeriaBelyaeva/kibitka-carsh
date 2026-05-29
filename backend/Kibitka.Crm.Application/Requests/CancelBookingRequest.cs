namespace Kibitka.Crm.Application.Requests;

public sealed record CancelBookingRequest(Guid UserId, Guid BookingId);
