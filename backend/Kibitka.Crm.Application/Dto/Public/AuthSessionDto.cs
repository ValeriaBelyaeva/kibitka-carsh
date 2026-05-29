namespace Kibitka.Crm.Application.Dto.Public;

public sealed record AuthSessionDto(
    string AccessToken,
    UserProfileDto User,
    PricingViewDto Pricing,
    TripViewDto? ActiveTrip);
