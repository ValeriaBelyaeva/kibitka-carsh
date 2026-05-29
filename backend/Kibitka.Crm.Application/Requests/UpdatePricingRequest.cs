namespace Kibitka.Crm.Application.Requests;

public sealed record UpdatePricingRequest(decimal UnlockFee, decimal MinuteFee, decimal KilometerFee);
