using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.ValueObjects;

namespace Kibitka.Crm.Application.Services;

public sealed class CrmApplicationService
{
    private readonly IUserAccountRepository _userAccountRepository;
    private readonly ICarRepository _carRepository;
    private readonly ITripRepository _tripRepository;
    private readonly IPricingPolicyRepository _pricingPolicyRepository;

    public CrmApplicationService(
        IUserAccountRepository userAccountRepository,
        ICarRepository carRepository,
        ITripRepository tripRepository,
        IPricingPolicyRepository pricingPolicyRepository)
    {
        _userAccountRepository = userAccountRepository ?? throw new ArgumentNullException(nameof(userAccountRepository));
        _carRepository = carRepository ?? throw new ArgumentNullException(nameof(carRepository));
        _tripRepository = tripRepository ?? throw new ArgumentNullException(nameof(tripRepository));
        _pricingPolicyRepository = pricingPolicyRepository ?? throw new ArgumentNullException(nameof(pricingPolicyRepository));
    }

    public CrmDashboardDto GetDashboard()
    {
        IReadOnlyCollection<UserAccount> users = _userAccountRepository.GetAll();
        IReadOnlyCollection<Car> cars = _carRepository.GetAll();
        IReadOnlyCollection<Trip> trips = _tripRepository.GetAll();
        PricingPolicy pricingPolicy = _pricingPolicyRepository.GetCurrent();

        int activeTripsCount = 0;
        decimal revenueTotal = 0;
        int completedTripsCount = 0;

        foreach (Trip trip in trips)
        {
            if (trip.Status is TripStatus.InProgress)
                activeTripsCount += 1;

            if (trip.Status is TripStatus.Completed)
            {
                completedTripsCount += 1;
                revenueTotal += trip.TotalPrice;
            }
        }

        decimal averageTripPrice = 0;

        if (completedTripsCount > 0)
            averageTripPrice = revenueTotal / completedTripsCount;

        return new CrmDashboardDto(
            users.Count,
            cars.Count,
            activeTripsCount,
            revenueTotal,
            decimal.Round(averageTripPrice, 2),
            pricingPolicy.UpdatedAt.ToUniversalTime().ToString("O"));
    }

    public IReadOnlyCollection<CrmUserDto> GetUsers()
    {
        IReadOnlyCollection<UserAccount> users = _userAccountRepository.GetAll();
        var result = new List<CrmUserDto>();

        foreach (UserAccount user in users)
        {
            result.Add(new CrmUserDto(
                user.Id,
                user.FullName,
                user.PhoneNumber,
                user.Balance,
                user.Status.ToString(),
                user.ActiveTripId?.ToString()));
        }

        return result;
    }

    public IReadOnlyCollection<CrmCarDto> GetCars()
    {
        IReadOnlyCollection<Car> cars = _carRepository.GetAll();
        var result = new List<CrmCarDto>();

        foreach (Car car in cars)
        {
            result.Add(new CrmCarDto(
                car.Id,
                car.Brand,
                car.Model,
                car.PlateNumber,
                car.Status.ToString(),
                car.BatteryPercent,
                car.UpdatedAt.ToUniversalTime().ToString("O"),
                car.Location.Latitude,
                car.Location.Longitude,
                car.AccentColor));
        }

        return result;
    }

    public IReadOnlyCollection<CrmTripDto> GetTrips()
    {
        IReadOnlyCollection<Trip> trips = _tripRepository.GetAll();
        var result = new List<CrmTripDto>();

        foreach (Trip trip in trips)
        {
            result.Add(new CrmTripDto(
                trip.Id,
                trip.UserId,
                trip.CarId,
                trip.Status.ToString(),
                trip.StartedAt.ToUniversalTime().ToString("O"),
                trip.CompletedAt?.ToUniversalTime().ToString("O"),
                trip.TotalPrice,
                trip.TotalDistanceKilometers,
                trip.RouteCheckpoints.Count));
        }

        return result;
    }

    public CrmPricingDto GetPricing()
    {
        PricingPolicy pricingPolicy = _pricingPolicyRepository.GetCurrent();

        return new CrmPricingDto(
            pricingPolicy.UnlockFee,
            pricingPolicy.MinuteFee,
            pricingPolicy.KilometerFee,
            pricingPolicy.HourFee,
            pricingPolicy.UpdatedAt.ToUniversalTime().ToString("O"));
    }

    public CrmPricingDto UpdatePricing(UpdatePricingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        PricingPolicy pricingPolicy = _pricingPolicyRepository.GetCurrent();
        pricingPolicy.Update(request.UnlockFee, request.MinuteFee, request.KilometerFee);
        _pricingPolicyRepository.Update(pricingPolicy);

        return GetPricing();
    }

    public CrmCarDto UpdateCarStatus(UpdateCarStatusRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        Car car = _carRepository.FindById(request.CarId)
            ?? throw new EntityNotFoundException("Car was not found.");

        if (!Enum.TryParse(request.Status, true, out CarStatus requestedStatus))
            throw new ArgumentException("Car status is invalid.", nameof(request));

        var location = new GeoPoint(request.Latitude, request.Longitude);

        switch (requestedStatus)
        {
            case CarStatus.Available:
                car.SetAvailable(location, request.BatteryPercent);
                break;
            case CarStatus.Maintenance:
                car.SetMaintenance(location);
                break;
            case CarStatus.OnTrip:
            case CarStatus.Reserved:
            case CarStatus.Undefined:
            default:
                throw new ArgumentException("Status cannot be manually set to requested value from CRM endpoint.", nameof(request));
        }

        _carRepository.Update(car);

        return new CrmCarDto(
            car.Id,
            car.Brand,
            car.Model,
            car.PlateNumber,
            car.Status.ToString(),
            car.BatteryPercent,
            car.UpdatedAt.ToUniversalTime().ToString("O"),
            car.Location.Latitude,
            car.Location.Longitude,
            car.AccentColor);
    }
}
