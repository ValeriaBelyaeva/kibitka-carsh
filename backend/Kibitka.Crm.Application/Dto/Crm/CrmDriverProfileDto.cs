namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmDriverProfileDto(
    Guid Id,
    Guid UserId,
    string LicenseNumber,
    string LicenseIssuedAt,
    string LicenseExpiresAt,
    string Status,
    string? VerifiedAtUtc,
    string? RejectionReason);
