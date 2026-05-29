namespace Kibitka.Crm.Application.Dto.Crm;

public sealed record CrmDashboardDto(
    int UsersCount,
    int CarsCount,
    int ActiveTripsCount,
    decimal RevenueTotal,
    decimal AverageTripPrice,
    string PricingUpdatedAtUtc);
