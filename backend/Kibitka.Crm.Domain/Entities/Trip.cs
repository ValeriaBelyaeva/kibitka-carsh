using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;
using Kibitka.Crm.Domain.ValueObjects;

namespace Kibitka.Crm.Domain.Entities;

public sealed class Trip
{
    private const double EarthRadiusKilometers = 6371d;

    private readonly List<RouteCheckpoint> _routeCheckpoints;

    public Trip(Guid id, Guid userId, Guid carId, DateTimeOffset startedAt, GeoPoint startPoint, Guid? bookingId = null)
    {
        Id = id;
        UserId = userId;
        CarId = carId;
        BookingId = bookingId;
        StartedAt = startedAt;
        Status = TripStatus.InProgress;

        _routeCheckpoints = new List<RouteCheckpoint>();
        AddRouteCheckpoint(startPoint, startedAt);
    }

    public static Trip Restore(
        Guid id,
        Guid? bookingId,
        Guid userId,
        Guid carId,
        DateTimeOffset startedAt,
        DateTimeOffset? completedAt,
        TripStatus status,
        decimal totalPrice,
        double totalDistanceKilometers,
        GeoPoint startPoint,
        IReadOnlyCollection<RouteCheckpoint> routeCheckpoints)
    {
        var trip = new Trip(id, userId, carId, startedAt, startPoint, bookingId)
        {
            CompletedAt = completedAt,
            Status = status,
            TotalPrice = totalPrice,
            TotalDistanceKilometers = totalDistanceKilometers,
        };

        trip._routeCheckpoints.Clear();

        foreach (RouteCheckpoint checkpoint in routeCheckpoints)
        {
            trip._routeCheckpoints.Add(checkpoint);
        }

        return trip;
    }

    public Guid Id { get; }

    public Guid UserId { get; }

    public Guid CarId { get; }

    public Guid? BookingId { get; }

    public DateTimeOffset StartedAt { get; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public TripStatus Status { get; private set; }

    public decimal TotalPrice { get; private set; }

    public double TotalDistanceKilometers { get; private set; }

    public IReadOnlyCollection<RouteCheckpoint> RouteCheckpoints => _routeCheckpoints.AsReadOnly();

    public TimeSpan Duration => (CompletedAt ?? DateTimeOffset.UtcNow) - StartedAt;

    public void AddRouteCheckpoint(GeoPoint point, DateTimeOffset timestamp)
    {
        if (Status is not TripStatus.InProgress)
            throw new BusinessRuleViolationException("Cannot add route points to a completed trip.");

        if (timestamp < StartedAt)
            throw new ArgumentOutOfRangeException(nameof(timestamp), "Checkpoint timestamp cannot be earlier than trip start.");

        RouteCheckpoint? previousCheckpoint = _routeCheckpoints.LastOrDefault();

        if (previousCheckpoint is not null && timestamp < previousCheckpoint.Timestamp)
            throw new ArgumentOutOfRangeException(nameof(timestamp), "Checkpoint timestamp cannot be earlier than previous checkpoint.");

        if (previousCheckpoint is not null)
        {
            double segmentDistance = CalculateDistanceKilometers(previousCheckpoint.Position, point);
            TotalDistanceKilometers += segmentDistance;
        }

        _routeCheckpoints.Add(new RouteCheckpoint(point, timestamp));
    }

    public void Complete(DateTimeOffset completedAt, decimal totalPrice)
    {
        if (Status is not TripStatus.InProgress)
            throw new BusinessRuleViolationException("Trip is already completed.");

        if (completedAt < StartedAt)
            throw new ArgumentOutOfRangeException(nameof(completedAt), "Trip completion time cannot be earlier than start.");

        if (totalPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(totalPrice), "Trip total price cannot be negative.");

        CompletedAt = completedAt;
        TotalPrice = totalPrice;
        Status = TripStatus.Completed;
    }

    public void Cancel(DateTimeOffset cancelledAt)
    {
        if (Status is not TripStatus.InProgress)
            throw new BusinessRuleViolationException("Only active trip can be cancelled.");

        if (cancelledAt < StartedAt)
            throw new ArgumentOutOfRangeException(nameof(cancelledAt), "Trip cancellation time cannot be earlier than start.");

        CompletedAt = cancelledAt;
        Status = TripStatus.Cancelled;
    }

    private static double CalculateDistanceKilometers(GeoPoint from, GeoPoint to)
    {
        double deltaLatitude = DegreesToRadians(to.Latitude - from.Latitude);
        double deltaLongitude = DegreesToRadians(to.Longitude - from.Longitude);

        double fromLatitude = DegreesToRadians(from.Latitude);
        double toLatitude = DegreesToRadians(to.Latitude);

        double a = Math.Pow(Math.Sin(deltaLatitude / 2), 2)
            + (Math.Cos(fromLatitude) * Math.Cos(toLatitude) * Math.Pow(Math.Sin(deltaLongitude / 2), 2));

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusKilometers * c;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * (Math.PI / 180d);
    }
}
