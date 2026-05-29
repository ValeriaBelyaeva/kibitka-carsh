namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmPricingDto(
    decimal UnlockFee,
    decimal MinuteFee,
    decimal KilometerFee,
    decimal HourFee,
    string UpdatedAtUtc);
