namespace Kibitka.Crm.Domain.Entities;

public sealed class PricingPolicy
{
    private const int MinutesInHour = 60;

    public PricingPolicy(Guid id, decimal unlockFee, decimal minuteFee, decimal kilometerFee)
    {
        if (unlockFee < 0)
            throw new ArgumentOutOfRangeException(nameof(unlockFee), "Unlock fee cannot be negative.");

        if (minuteFee < 0)
            throw new ArgumentOutOfRangeException(nameof(minuteFee), "Minute fee cannot be negative.");

        if (kilometerFee < 0)
            throw new ArgumentOutOfRangeException(nameof(kilometerFee), "Kilometer fee cannot be negative.");

        Id = id;
        UnlockFee = unlockFee;
        MinuteFee = minuteFee;
        KilometerFee = kilometerFee;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public static PricingPolicy Restore(Guid id, decimal unlockFee, decimal minuteFee, decimal kilometerFee, DateTimeOffset updatedAt)
    {
        var pricingPolicy = new PricingPolicy(id, unlockFee, minuteFee, kilometerFee)
        {
            UpdatedAt = updatedAt,
        };

        return pricingPolicy;
    }

    public Guid Id { get; }

    public decimal UnlockFee { get; private set; }

    public decimal MinuteFee { get; private set; }

    public decimal KilometerFee { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public decimal HourFee => MinuteFee * MinutesInHour;

    public decimal CalculateTotalPrice(TimeSpan tripDuration, double distanceKilometers)
    {
        if (tripDuration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(tripDuration), "Trip duration cannot be negative.");

        if (distanceKilometers < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKilometers), "Trip distance cannot be negative.");

        decimal billableMinutes = (decimal)Math.Ceiling(tripDuration.TotalMinutes);
        decimal billableDistance = (decimal)distanceKilometers;

        return UnlockFee + (billableMinutes * MinuteFee) + (billableDistance * KilometerFee);
    }

    public void Update(decimal unlockFee, decimal minuteFee, decimal kilometerFee)
    {
        if (unlockFee < 0)
            throw new ArgumentOutOfRangeException(nameof(unlockFee), "Unlock fee cannot be negative.");

        if (minuteFee < 0)
            throw new ArgumentOutOfRangeException(nameof(minuteFee), "Minute fee cannot be negative.");

        if (kilometerFee < 0)
            throw new ArgumentOutOfRangeException(nameof(kilometerFee), "Kilometer fee cannot be negative.");

        UnlockFee = unlockFee;
        MinuteFee = minuteFee;
        KilometerFee = kilometerFee;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
