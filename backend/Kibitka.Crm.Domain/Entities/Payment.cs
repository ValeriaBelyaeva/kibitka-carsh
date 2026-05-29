using Kibitka.Crm.Domain.Enums;

namespace Kibitka.Crm.Domain.Entities;

public sealed class Payment
{
    public Payment(Guid id, Guid tripId, Guid userId, decimal amount, string paymentMethod, DateTimeOffset createdAt)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount cannot be negative.");

        if (string.IsNullOrWhiteSpace(paymentMethod))
            throw new ArgumentException("Payment method is empty.", nameof(paymentMethod));

        Id = id;
        TripId = tripId;
        UserId = userId;
        Amount = amount;
        PaymentMethod = paymentMethod;
        Status = PaymentStatus.Pending;
        CreatedAt = createdAt;
    }

    public static Payment Restore(
        Guid id,
        Guid tripId,
        Guid userId,
        decimal amount,
        PaymentStatus status,
        string paymentMethod,
        string? providerReference,
        DateTimeOffset createdAt,
        DateTimeOffset? capturedAt)
    {
        var payment = new Payment(id, tripId, userId, amount, paymentMethod, createdAt)
        {
            Status = status,
            ProviderReference = providerReference,
            CapturedAt = capturedAt,
        };

        return payment;
    }

    public Guid Id { get; }

    public Guid TripId { get; }

    public Guid UserId { get; }

    public decimal Amount { get; }

    public PaymentStatus Status { get; private set; }

    public string PaymentMethod { get; }

    public string? ProviderReference { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? CapturedAt { get; private set; }

    public void Capture(string providerReference, DateTimeOffset capturedAt)
    {
        if (string.IsNullOrWhiteSpace(providerReference))
            throw new ArgumentException("Payment provider reference is empty.", nameof(providerReference));

        Status = PaymentStatus.Captured;
        ProviderReference = providerReference;
        CapturedAt = capturedAt;
    }

    public void Fail(string providerReference)
    {
        if (string.IsNullOrWhiteSpace(providerReference))
            throw new ArgumentException("Payment provider reference is empty.", nameof(providerReference));

        Status = PaymentStatus.Failed;
        ProviderReference = providerReference;
    }
}
