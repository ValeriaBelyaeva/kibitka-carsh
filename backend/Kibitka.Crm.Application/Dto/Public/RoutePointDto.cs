namespace Kibitka.Crm.Application.Dto.Public;

public sealed record RoutePointDto(
    double Latitude,
    double Longitude,
    string TimestampUtc);
