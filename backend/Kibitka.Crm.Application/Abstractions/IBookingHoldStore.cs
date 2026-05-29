namespace Kibitka.Crm.Application.Abstractions;

public interface IBookingHoldStore
{
    bool TryHoldCar(Guid carId, Guid userId, Guid bookingId, TimeSpan ttl);

    bool IsHeldByAnotherUser(Guid carId, Guid userId);

    void ReleaseCar(Guid carId, Guid bookingId);

    TimeSpan? GetRemainingTtl(Guid carId);
}
