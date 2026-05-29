namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmCarDto(
    Guid Id,
    string Brand,
    string Model,
    string PlateNumber,
    string Status,
    int BatteryPercent,
    string UpdatedAtUtc,
    double Latitude,
    double Longitude,
    string AccentColor);
