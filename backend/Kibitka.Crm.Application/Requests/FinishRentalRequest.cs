namespace Kibitka.Crm.Application.Requests;

public sealed record FinishRentalRequest(Guid UserId, Guid TripId, int BatteryPercent, double Latitude, double Longitude);
