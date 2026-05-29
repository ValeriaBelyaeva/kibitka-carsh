using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Abstractions;

public interface IDriverProfileRepository
{
    DriverProfile? FindById(Guid id);

    DriverProfile? FindByUserId(Guid userId);

    IReadOnlyCollection<DriverProfile> GetAll();

    void Add(DriverProfile profile);

    void Update(DriverProfile profile);
}
