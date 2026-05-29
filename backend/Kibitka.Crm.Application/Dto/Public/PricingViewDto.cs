namespace Kibitka.Crm.Application.Dto.Public;

public sealed record PricingViewDto(
    decimal UnlockFee,
    decimal MinuteFee,
    decimal KilometerFee,
    decimal HourFee);
