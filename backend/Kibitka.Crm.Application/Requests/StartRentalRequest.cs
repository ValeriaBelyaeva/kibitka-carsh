namespace Kibitka.Crm.Application.Requests;

public sealed record StartRentalRequest(Guid UserId, Guid CarId);
