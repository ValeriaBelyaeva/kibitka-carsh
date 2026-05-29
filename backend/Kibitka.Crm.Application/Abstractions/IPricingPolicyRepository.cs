using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Abstractions;

public interface IPricingPolicyRepository
{
    PricingPolicy GetCurrent();

    void Update(PricingPolicy pricingPolicy);
}
