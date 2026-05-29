using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Abstractions;

public interface IPaymentRepository
{
    Payment? FindById(Guid id);

    Payment? FindByTripId(Guid tripId);

    IReadOnlyCollection<Payment> GetAll();

    void Add(Payment payment);
}
