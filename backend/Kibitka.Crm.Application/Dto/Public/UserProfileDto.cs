namespace Kibitka.Crm.Application.Dto.Public;

public sealed record UserProfileDto(
    Guid Id,
    string FullName,
    string PhoneNumber,
    decimal Balance,
    string Status,
    bool HasActiveTrip);
