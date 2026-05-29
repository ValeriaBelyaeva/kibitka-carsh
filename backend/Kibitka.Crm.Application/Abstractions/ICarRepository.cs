using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Abstractions;

public interface ICarRepository
{
    Car? FindById(Guid id);

    IReadOnlyCollection<Car> GetAll();

    IReadOnlyCollection<Car> FindAvailableCars();

    void Add(Car car);

    void Update(Car car);
}
