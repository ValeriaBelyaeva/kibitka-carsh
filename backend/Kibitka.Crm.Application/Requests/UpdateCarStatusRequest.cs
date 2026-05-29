namespace Kibitka.Crm.Application.Requests;

public sealed record UpdateCarStatusRequest(Guid CarId, string Status, int BatteryPercent, double Latitude, double Longitude);
