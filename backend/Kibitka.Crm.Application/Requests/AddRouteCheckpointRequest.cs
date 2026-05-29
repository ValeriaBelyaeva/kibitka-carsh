namespace Kibitka.Crm.Application.Requests;

public sealed record AddRouteCheckpointRequest(Guid TripId, double Latitude, double Longitude, DateTimeOffset Timestamp);
