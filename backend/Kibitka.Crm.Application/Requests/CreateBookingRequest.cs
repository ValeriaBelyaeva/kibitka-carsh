namespace Kibitka.Crm.Application.Requests;

public sealed record CreateBookingRequest(Guid UserId, Guid CarId);
