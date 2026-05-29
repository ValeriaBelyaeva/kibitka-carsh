namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmUserDto(
    Guid Id,
    string FullName,
    string PhoneNumber,
    decimal Balance,
    string Status,
    string? ActiveTripId);
