namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmTripDto(
    Guid Id,
    Guid UserId,
    Guid CarId,
    string Status,
    string StartedAtUtc,
    string? CompletedAtUtc,
    decimal TotalPrice,
    double TotalDistanceKilometers,
    int RoutePointsCount);
