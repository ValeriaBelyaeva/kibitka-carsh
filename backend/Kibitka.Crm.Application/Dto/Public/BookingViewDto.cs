namespace Kibitka.Crm.Application.Dto.Public;

public sealed record BookingViewDto(
    Guid Id,
    Guid UserId,
    Guid CarId,
    string Status,
    string CreatedAtUtc,
    string ExpiresAtUtc,
    string? ConfirmedAtUtc,
    string? CancelledAtUtc,
    int RemainingTtlSeconds);
