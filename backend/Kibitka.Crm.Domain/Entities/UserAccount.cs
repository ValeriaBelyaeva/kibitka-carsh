using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;

namespace Kibitka.Crm.Domain.Entities;

public sealed class UserAccount
{
    private const decimal MinTopUpAmount = 50m;

    public UserAccount(Guid id, string fullName, string phoneNumber, decimal balance, UserStatus status)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("User full name is empty.", nameof(fullName));

        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("User phone number is empty.", nameof(phoneNumber));

        if (balance < 0)
            throw new ArgumentOutOfRangeException(nameof(balance), "User balance cannot be negative.");

        Id = id;
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Balance = balance;
        Status = status;
    }

    public static UserAccount Restore(
        Guid id,
        string fullName,
        string phoneNumber,
        decimal balance,
        UserStatus status,
        Guid? activeTripId)
    {
        var user = new UserAccount(id, fullName, phoneNumber, balance, status)
        {
            ActiveTripId = activeTripId,
        };

        return user;
    }

    public Guid Id { get; }

    public string FullName { get; }

    public string PhoneNumber { get; }

    public decimal Balance { get; private set; }

    public UserStatus Status { get; private set; }

    public Guid? ActiveTripId { get; private set; }

    public void EnsureCanStartTrip(decimal minimalBalance)
    {
        if (Status is not UserStatus.Active)
            throw new BusinessRuleViolationException("User account is not active.");

        if (ActiveTripId is not null)
            throw new BusinessRuleViolationException("User already has an active trip.");

        if (Balance < minimalBalance)
            throw new BusinessRuleViolationException("User balance is too low to start a trip.");
    }

    public void StartTrip(Guid tripId)
    {
        if (ActiveTripId is not null)
            throw new BusinessRuleViolationException("User already has an active trip.");

        ActiveTripId = tripId;
    }

    public void FinishTrip()
    {
        ActiveTripId = null;
    }

    public void Charge(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Charge amount must be positive.");

        if (Balance < amount)
            throw new BusinessRuleViolationException("Insufficient balance.");

        Balance -= amount;
    }

    public void TopUp(decimal amount)
    {
        if (amount < MinTopUpAmount)
            throw new ArgumentOutOfRangeException(nameof(amount), $"Top-up amount must be at least {MinTopUpAmount}.");

        Balance += amount;
    }

    public void Suspend()
    {
        Status = UserStatus.Suspended;
    }

    public void Activate()
    {
        Status = UserStatus.Active;
    }
}
