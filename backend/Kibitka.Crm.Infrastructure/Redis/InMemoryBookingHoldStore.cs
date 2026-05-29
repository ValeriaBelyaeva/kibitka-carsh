using Kibitka.Crm.Application.Abstractions;

namespace Kibitka.Crm.Infrastructure.Redis;

public sealed class InMemoryBookingHoldStore : IBookingHoldStore
{
    private readonly object _syncRoot = new();
    private readonly Dictionary<Guid, BookingHold> _holdsByCarId = new();

    public bool TryHoldCar(Guid carId, Guid userId, Guid bookingId, TimeSpan ttl)
    {
        lock (_syncRoot)
        {
            RemoveExpiredHolds(DateTimeOffset.UtcNow);

            if (_holdsByCarId.TryGetValue(carId, out BookingHold existingHold))
                return existingHold.UserId == userId;

            _holdsByCarId[carId] = new BookingHold(userId, bookingId, DateTimeOffset.UtcNow.Add(ttl));
            return true;
        }
    }

    public bool IsHeldByAnotherUser(Guid carId, Guid userId)
    {
        lock (_syncRoot)
        {
            RemoveExpiredHolds(DateTimeOffset.UtcNow);
            return _holdsByCarId.TryGetValue(carId, out BookingHold hold) && hold.UserId != userId;
        }
    }

    public void ReleaseCar(Guid carId, Guid bookingId)
    {
        lock (_syncRoot)
        {
            if (_holdsByCarId.TryGetValue(carId, out BookingHold hold) && hold.BookingId == bookingId)
                _holdsByCarId.Remove(carId);
        }
    }

    public TimeSpan? GetRemainingTtl(Guid carId)
    {
        lock (_syncRoot)
        {
            RemoveExpiredHolds(DateTimeOffset.UtcNow);

            if (!_holdsByCarId.TryGetValue(carId, out BookingHold hold))
                return null;

            return hold.ExpiresAt - DateTimeOffset.UtcNow;
        }
    }

    private void RemoveExpiredHolds(DateTimeOffset now)
    {
        foreach (Guid carId in _holdsByCarId.Where(item => item.Value.ExpiresAt <= now).Select(item => item.Key).ToList())
        {
            _holdsByCarId.Remove(carId);
        }
    }

    private sealed record BookingHold(Guid UserId, Guid BookingId, DateTimeOffset ExpiresAt);
}
