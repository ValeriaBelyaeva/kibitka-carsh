using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;
using Kibitka.Crm.Domain.ValueObjects;

namespace Kibitka.Crm.Domain.Entities;

public sealed class Car
{
    private const int MinBatteryPercent = 0;
    private const int MaxBatteryPercent = 100;

    public Car(
        Guid id,
        string brand,
        string model,
        string plateNumber,
        string accentColor,
        int batteryPercent,
        GeoPoint location,
        CarStatus status)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Car brand is empty.", nameof(brand));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Car model is empty.", nameof(model));

        if (string.IsNullOrWhiteSpace(plateNumber))
            throw new ArgumentException("Car plate number is empty.", nameof(plateNumber));

        if (string.IsNullOrWhiteSpace(accentColor))
            throw new ArgumentException("Car accent color is empty.", nameof(accentColor));

        if (batteryPercent < MinBatteryPercent || batteryPercent > MaxBatteryPercent)
            throw new ArgumentOutOfRangeException(nameof(batteryPercent), "Battery percent must be in range [0, 100].");

        Id = id;
        Brand = brand;
        Model = model;
        PlateNumber = plateNumber;
        AccentColor = accentColor;
        BatteryPercent = batteryPercent;
        Location = location ?? throw new ArgumentNullException(nameof(location));
        Status = status;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public static Car Restore(
        Guid id,
        string brand,
        string model,
        string plateNumber,
        string accentColor,
        int batteryPercent,
        GeoPoint location,
        CarStatus status,
        Guid? assignedUserId,
        Guid? assignedTripId,
        DateTimeOffset updatedAt)
    {
        var car = new Car(id, brand, model, plateNumber, accentColor, batteryPercent, location, status)
        {
            AssignedUserId = assignedUserId,
            AssignedTripId = assignedTripId,
            UpdatedAt = updatedAt,
        };

        return car;
    }

    public Guid Id { get; }

    public string Brand { get; }

    public string Model { get; }

    public string PlateNumber { get; }

    public string AccentColor { get; }

    public int BatteryPercent { get; private set; }

    public CarStatus Status { get; private set; }

    public GeoPoint Location { get; private set; }

    public Guid? AssignedUserId { get; private set; }

    public Guid? AssignedTripId { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public string DisplayName => $"{Brand} {Model}";

    public void Reserve(Guid userId)
    {
        if (Status is not CarStatus.Available)
            throw new BusinessRuleViolationException("Car is not available for reservation.");

        AssignedUserId = userId;
        Status = CarStatus.Reserved;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void StartTrip(Guid userId, Guid tripId)
    {
        if (Status is not CarStatus.Available && Status is not CarStatus.Reserved)
            throw new BusinessRuleViolationException("Car is not available for trip start.");

        if (AssignedUserId is not null && AssignedUserId != userId)
            throw new BusinessRuleViolationException("Car is reserved by another user.");

        AssignedUserId = userId;
        AssignedTripId = tripId;
        Status = CarStatus.OnTrip;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void CompleteTrip(GeoPoint location, int batteryPercent)
    {
        if (Status is not CarStatus.OnTrip)
            throw new BusinessRuleViolationException("Car is not on an active trip.");

        if (batteryPercent < MinBatteryPercent || batteryPercent > MaxBatteryPercent)
            throw new ArgumentOutOfRangeException(nameof(batteryPercent), "Battery percent must be in range [0, 100].");

        Location = location ?? throw new ArgumentNullException(nameof(location));
        BatteryPercent = batteryPercent;
        AssignedTripId = null;
        AssignedUserId = null;
        Status = CarStatus.Available;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SetMaintenance(GeoPoint location)
    {
        Location = location ?? throw new ArgumentNullException(nameof(location));
        AssignedTripId = null;
        AssignedUserId = null;
        Status = CarStatus.Maintenance;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SetAvailable(GeoPoint location, int batteryPercent)
    {
        if (batteryPercent < MinBatteryPercent || batteryPercent > MaxBatteryPercent)
            throw new ArgumentOutOfRangeException(nameof(batteryPercent), "Battery percent must be in range [0, 100].");

        Location = location ?? throw new ArgumentNullException(nameof(location));
        BatteryPercent = batteryPercent;
        AssignedTripId = null;
        AssignedUserId = null;
        Status = CarStatus.Available;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateLocation(GeoPoint location)
    {
        Location = location ?? throw new ArgumentNullException(nameof(location));
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
