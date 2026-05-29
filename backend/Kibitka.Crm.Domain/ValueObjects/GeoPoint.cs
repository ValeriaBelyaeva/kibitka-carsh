namespace Kibitka.Crm.Domain.ValueObjects;

public sealed record GeoPoint
{
    private const double MaxLatitude = 90;
    private const double MinLatitude = -90;
    private const double MaxLongitude = 180;
    private const double MinLongitude = -180;

    public GeoPoint(double latitude, double longitude)
    {
        if (latitude < MinLatitude || latitude > MaxLatitude)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be in range [-90, 90].");

        if (longitude < MinLongitude || longitude > MaxLongitude)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be in range [-180, 180].");

        Latitude = latitude;
        Longitude = longitude;
    }

    public double Latitude { get; }

    public double Longitude { get; }
}
