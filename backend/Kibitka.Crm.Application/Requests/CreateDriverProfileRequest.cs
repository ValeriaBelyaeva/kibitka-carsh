namespace Kibitka.Crm.Application.Requests;

public sealed record CreateDriverProfileRequest(
    Guid UserId,
    string LicenseNumber,
    DateOnly LicenseIssuedAt,
    DateOnly LicenseExpiresAt);
