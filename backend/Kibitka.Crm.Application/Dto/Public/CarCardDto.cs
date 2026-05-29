namespace Kibitka.Crm.Application.Dto.Public;

public sealed record CarCardDto(
    Guid Id,
    string DisplayName,
    string PlateNumber,
    string AccentColor,
    int BatteryPercent,
    string Status,
    double Latitude,
    double Longitude);
