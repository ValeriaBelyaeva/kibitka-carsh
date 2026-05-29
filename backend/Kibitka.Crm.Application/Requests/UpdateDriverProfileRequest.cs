namespace Kibitka.Crm.Application.Requests;

public sealed record UpdateDriverProfileRequest(
    string LicenseNumber,
    DateOnly LicenseIssuedAt,
    DateOnly LicenseExpiresAt);
