using Kibitka.Crm.Application.Abstractions;
using StackExchange.Redis;

namespace Kibitka.Crm.Infrastructure.Redis;

public sealed class RedisBookingHoldStore : IBookingHoldStore
{
    private readonly Lazy<ConnectionMultiplexer> _connection;

    public RedisBookingHoldStore(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Redis connection string is empty.", nameof(connectionString));

        _connection = new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(connectionString));
    }

    public bool TryHoldCar(Guid carId, Guid userId, Guid bookingId, TimeSpan ttl)
    {
        string key = BuildKey(carId);
        string value = BuildValue(userId, bookingId);

        return Database.StringSet(key, value, ttl, when: When.NotExists);
    }

    public bool IsHeldByAnotherUser(Guid carId, Guid userId)
    {
        RedisValue value = Database.StringGet(BuildKey(carId));

        if (!value.HasValue)
            return false;

        string[] parts = value.ToString().Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts.Length > 0 && Guid.TryParse(parts[0], out Guid heldUserId) && heldUserId != userId;
    }

    public void ReleaseCar(Guid carId, Guid bookingId)
    {
        string key = BuildKey(carId);
        RedisValue value = Database.StringGet(key);

        if (!value.HasValue)
            return;

        string[] parts = value.ToString().Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length >= 2 && Guid.TryParse(parts[1], out Guid heldBookingId) && heldBookingId == bookingId)
            Database.KeyDelete(key);
    }

    public TimeSpan? GetRemainingTtl(Guid carId)
    {
        return Database.KeyTimeToLive(BuildKey(carId));
    }

    private IDatabase Database => _connection.Value.GetDatabase();

    private static string BuildKey(Guid carId) => $"kibitka:booking-hold:car:{carId:N}";

    private static string BuildValue(Guid userId, Guid bookingId) => $"{userId:N}:{bookingId:N}";
}
