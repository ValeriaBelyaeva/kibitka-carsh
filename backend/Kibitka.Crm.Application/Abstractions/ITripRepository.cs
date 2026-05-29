using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Abstractions;

public interface ITripRepository
{
    Trip? FindById(Guid id);

    Trip? FindActiveByUserId(Guid userId);

    IReadOnlyCollection<Trip> GetAll();

    void Add(Trip trip);

    void Update(Trip trip);
}
