using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Services;

public sealed class PaymentsApplicationService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentsApplicationService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
    }

    public IReadOnlyCollection<CrmPaymentDto> GetPayments()
    {
        return _paymentRepository.GetAll().Select(BuildPayment).ToList();
    }

    public CrmPaymentDto GetPayment(Guid paymentId)
    {
        Payment payment = _paymentRepository.FindById(paymentId)
            ?? throw new EntityNotFoundException("Payment was not found.");

        return BuildPayment(payment);
    }

    private static CrmPaymentDto BuildPayment(Payment payment)
    {
        return new CrmPaymentDto(
            payment.Id,
            payment.TripId,
            payment.UserId,
            payment.Amount,
            payment.Status.ToString(),
            payment.PaymentMethod,
            payment.ProviderReference,
            payment.CreatedAt.ToUniversalTime().ToString("O"),
            payment.CapturedAt?.ToUniversalTime().ToString("O"));
    }
}
