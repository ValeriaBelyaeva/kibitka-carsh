namespace Kibitka.Crm.Application.Dto.Public;

public sealed record TripViewDto(
    Guid Id,
    Guid UserId,
    Guid CarId,
    string Status,
    string StartedAtUtc,
    string? CompletedAtUtc,
    decimal TotalPrice,
    double TotalDistanceKilometers,
    IReadOnlyCollection<RoutePointDto> RoutePoints);
