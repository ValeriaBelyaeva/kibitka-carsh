namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmBookingDto(
    Guid Id,
    Guid UserId,
    Guid CarId,
    string Status,
    string CreatedAtUtc,
    string ExpiresAtUtc,
    string? ConfirmedAtUtc,
    string? CancelledAtUtc);
