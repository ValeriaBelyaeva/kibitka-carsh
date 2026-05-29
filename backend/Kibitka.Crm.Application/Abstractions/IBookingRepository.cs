using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Abstractions;

public interface IBookingRepository
{
    Booking? FindById(Guid id);

    Booking? FindActiveByUserId(Guid userId, DateTimeOffset now);

    Booking? FindActiveByUserAndCar(Guid userId, Guid carId, DateTimeOffset now);

    IReadOnlyCollection<Booking> GetAll();

    void Add(Booking booking);

    void Update(Booking booking);
}
