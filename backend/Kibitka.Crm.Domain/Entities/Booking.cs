using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;

namespace Kibitka.Crm.Domain.Entities;

public sealed class Booking
{
    public Booking(Guid id, Guid userId, Guid carId, DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        if (expiresAt <= createdAt)
            throw new ArgumentOutOfRangeException(nameof(expiresAt), "Booking expiry time must be later than creation time.");

        Id = id;
        UserId = userId;
        CarId = carId;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        Status = BookingStatus.Active;
        UpdatedAt = createdAt;
    }

    public static Booking Restore(
        Guid id,
        Guid userId,
        Guid carId,
        BookingStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset expiresAt,
        DateTimeOffset? confirmedAt,
        DateTimeOffset? cancelledAt,
        DateTimeOffset updatedAt)
    {
        var booking = new Booking(id, userId, carId, createdAt, expiresAt)
        {
            Status = status,
            ConfirmedAt = confirmedAt,
            CancelledAt = cancelledAt,
            UpdatedAt = updatedAt,
        };

        return booking;
    }

    public Guid Id { get; }

    public Guid UserId { get; }

    public Guid CarId { get; }

    public BookingStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset ExpiresAt { get; }

    public DateTimeOffset? ConfirmedAt { get; private set; }

    public DateTimeOffset? CancelledAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public bool IsActiveAt(DateTimeOffset now) => Status is BookingStatus.Active && ExpiresAt > now;

    public void EnsureActive(DateTimeOffset now)
    {
        if (!IsActiveAt(now))
            throw new BusinessRuleViolationException("Booking is not active.");
    }

    public void Confirm(DateTimeOffset confirmedAt)
    {
        EnsureActive(confirmedAt);
        Status = BookingStatus.Confirmed;
        ConfirmedAt = confirmedAt;
        UpdatedAt = confirmedAt;
    }

    public void Cancel(DateTimeOffset cancelledAt)
    {
        if (Status is not BookingStatus.Active)
            throw new BusinessRuleViolationException("Only active booking can be cancelled.");

        Status = BookingStatus.Cancelled;
        CancelledAt = cancelledAt;
        UpdatedAt = cancelledAt;
    }

    public void Expire(DateTimeOffset expiredAt)
    {
        if (Status is not BookingStatus.Active)
            return;

        if (expiredAt < ExpiresAt)
            throw new ArgumentOutOfRangeException(nameof(expiredAt), "Booking cannot expire before its expiry time.");

        Status = BookingStatus.Expired;
        CancelledAt = expiredAt;
        UpdatedAt = expiredAt;
    }
}
