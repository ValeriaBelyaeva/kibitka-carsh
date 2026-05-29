using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;

namespace Kibitka.Crm.Domain.Entities;

public sealed class DriverProfile
{
    public DriverProfile(
        Guid id,
        Guid userId,
        string licenseNumber,
        DateOnly licenseIssuedAt,
        DateOnly licenseExpiresAt,
        DriverProfileStatus status)
    {
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("Driver license number is empty.", nameof(licenseNumber));

        if (licenseExpiresAt <= licenseIssuedAt)
            throw new ArgumentOutOfRangeException(nameof(licenseExpiresAt), "License expiry date must be later than issue date.");

        Id = id;
        UserId = userId;
        LicenseNumber = licenseNumber;
        LicenseIssuedAt = licenseIssuedAt;
        LicenseExpiresAt = licenseExpiresAt;
        Status = status;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public static DriverProfile Restore(
        Guid id,
        Guid userId,
        string licenseNumber,
        DateOnly licenseIssuedAt,
        DateOnly licenseExpiresAt,
        DriverProfileStatus status,
        DateTimeOffset? verifiedAt,
        string? rejectionReason,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        var profile = new DriverProfile(id, userId, licenseNumber, licenseIssuedAt, licenseExpiresAt, status)
        {
            VerifiedAt = verifiedAt,
            RejectionReason = rejectionReason,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt,
        };

        return profile;
    }

    public Guid Id { get; }

    public Guid UserId { get; }

    public string LicenseNumber { get; private set; }

    public DateOnly LicenseIssuedAt { get; private set; }

    public DateOnly LicenseExpiresAt { get; private set; }

    public DriverProfileStatus Status { get; private set; }

    public DateTimeOffset? VerifiedAt { get; private set; }

    public string? RejectionReason { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public void UpdateLicense(string licenseNumber, DateOnly licenseIssuedAt, DateOnly licenseExpiresAt)
    {
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("Driver license number is empty.", nameof(licenseNumber));

        if (licenseExpiresAt <= licenseIssuedAt)
            throw new ArgumentOutOfRangeException(nameof(licenseExpiresAt), "License expiry date must be later than issue date.");

        LicenseNumber = licenseNumber;
        LicenseIssuedAt = licenseIssuedAt;
        LicenseExpiresAt = licenseExpiresAt;
        Status = DriverProfileStatus.Pending;
        VerifiedAt = null;
        RejectionReason = null;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void EnsureVerified(DateOnly today)
    {
        if (Status is not DriverProfileStatus.Verified)
            throw new BusinessRuleViolationException("Driver profile is not verified.");

        if (LicenseExpiresAt < today)
            throw new BusinessRuleViolationException("Driver license has expired.");
    }

    public void Verify(DateTimeOffset verifiedAt)
    {
        Status = DriverProfileStatus.Verified;
        VerifiedAt = verifiedAt;
        RejectionReason = null;
        UpdatedAt = verifiedAt;
    }

    public void Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Driver profile rejection reason is empty.", nameof(reason));

        Status = DriverProfileStatus.Rejected;
        VerifiedAt = null;
        RejectionReason = reason;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
