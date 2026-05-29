namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmPaymentDto(
    Guid Id,
    Guid TripId,
    Guid UserId,
    decimal Amount,
    string Status,
    string PaymentMethod,
    string? ProviderReference,
    string CreatedAtUtc,
    string? CapturedAtUtc);
