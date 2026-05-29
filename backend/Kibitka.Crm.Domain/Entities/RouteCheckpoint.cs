using Kibitka.Crm.Domain.ValueObjects;

namespace Kibitka.Crm.Domain.Entities;

public sealed class RouteCheckpoint
{
    public RouteCheckpoint(GeoPoint position, DateTimeOffset timestamp)
    {
        Position = position ?? throw new ArgumentNullException(nameof(position));
        Timestamp = timestamp;
    }

    public GeoPoint Position { get; }

    public DateTimeOffset Timestamp { get; }
}
