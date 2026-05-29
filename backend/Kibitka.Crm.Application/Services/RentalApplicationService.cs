using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;
using Kibitka.Crm.Domain.ValueObjects;

namespace Kibitka.Crm.Application.Services;

public sealed class RentalApplicationService
{
    private const decimal MinStartBalance = 150m;

    private readonly IUserAccountRepository _userAccountRepository;
    private readonly IDriverProfileRepository _driverProfileRepository;
    private readonly ICarRepository _carRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ITripRepository _tripRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPricingPolicyRepository _pricingPolicyRepository;
    private readonly IBookingHoldStore _bookingHoldStore;
    private readonly IClock _clock;

    public RentalApplicationService(
        IUserAccountRepository userAccountRepository,
        IDriverProfileRepository driverProfileRepository,
        ICarRepository carRepository,
        IBookingRepository bookingRepository,
        ITripRepository tripRepository,
        IPaymentRepository paymentRepository,
        IPricingPolicyRepository pricingPolicyRepository,
        IBookingHoldStore bookingHoldStore,
        IClock clock)
    {
        _userAccountRepository = userAccountRepository ?? throw new ArgumentNullException(nameof(userAccountRepository));
        _driverProfileRepository = driverProfileRepository ?? throw new ArgumentNullException(nameof(driverProfileRepository));
        _carRepository = carRepository ?? throw new ArgumentNullException(nameof(carRepository));
        _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
        _tripRepository = tripRepository ?? throw new ArgumentNullException(nameof(tripRepository));
        _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
        _pricingPolicyRepository = pricingPolicyRepository ?? throw new ArgumentNullException(nameof(pricingPolicyRepository));
        _bookingHoldStore = bookingHoldStore ?? throw new ArgumentNullException(nameof(bookingHoldStore));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public TripViewDto? FindActiveTrip(Guid userId)
    {
        Trip? trip = _tripRepository.FindActiveByUserId(userId);

        if (trip is null)
            return null;

        return BuildTrip(trip);
    }

    public TripViewDto GetTrip(Guid tripId)
    {
        Trip trip = _tripRepository.FindById(tripId)
            ?? throw new EntityNotFoundException("Trip was not found.");

        return BuildTrip(trip);
    }

    public IReadOnlyCollection<RoutePointDto> GetRoute(Guid tripId)
    {
        Trip trip = _tripRepository.FindById(tripId)
            ?? throw new EntityNotFoundException("Trip was not found.");

        return BuildRoute(trip);
    }

    public RentalStartResultDto StartRental(StartRentalRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        UserAccount user = _userAccountRepository.FindById(request.UserId)
            ?? throw new EntityNotFoundException("User was not found.");

        Car car = _carRepository.FindById(request.CarId)
            ?? throw new EntityNotFoundException("Car was not found.");

        DateTimeOffset now = _clock.GetUtcNow();
        DriverProfile profile = _driverProfileRepository.FindByUserId(user.Id)
            ?? throw new BusinessRuleViolationException("Driver profile was not found.");

        profile.EnsureVerified(DateOnly.FromDateTime(now.UtcDateTime));
        user.EnsureCanStartTrip(MinStartBalance);

        Trip? activeTrip = _tripRepository.FindActiveByUserId(user.Id);

        if (activeTrip is not null)
            throw new BusinessRuleViolationException("User already has an active trip.");

        if (_bookingHoldStore.IsHeldByAnotherUser(car.Id, user.Id))
            throw new BusinessRuleViolationException("Car is temporarily held by another user.");

        Booking? booking = _bookingRepository.FindActiveByUserAndCar(user.Id, car.Id, now);
        var trip = new Trip(Guid.NewGuid(), user.Id, car.Id, now, car.Location, booking?.Id);

        user.StartTrip(trip.Id);
        car.StartTrip(user.Id, trip.Id);
        booking?.Confirm(now);
        if (booking is not null)
            _bookingHoldStore.ReleaseCar(car.Id, booking.Id);

        _tripRepository.Add(trip);
        _userAccountRepository.Update(user);
        _carRepository.Update(car);

        if (booking is not null)
            _bookingRepository.Update(booking);

        UserProfileDto userProfile = BuildUserProfile(user);
        TripViewDto tripView = BuildTrip(trip);

        return new RentalStartResultDto(userProfile, tripView);
    }

    public RentalFinishResultDto FinishRental(FinishRentalRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        UserAccount user = _userAccountRepository.FindById(request.UserId)
            ?? throw new EntityNotFoundException("User was not found.");

        Trip trip = _tripRepository.FindById(request.TripId)
            ?? throw new EntityNotFoundException("Trip was not found.");

        Car car = _carRepository.FindById(trip.CarId)
            ?? throw new EntityNotFoundException("Trip car was not found.");

        if (trip.UserId != user.Id)
            throw new BusinessRuleViolationException("Trip does not belong to this user.");

        if (trip.Status is not TripStatus.InProgress)
            throw new BusinessRuleViolationException("Trip has already been completed.");

        DateTimeOffset finishedAt = _clock.GetUtcNow();
        var finishPoint = new GeoPoint(request.Latitude, request.Longitude);

        trip.AddRouteCheckpoint(finishPoint, finishedAt);

        PricingPolicy pricingPolicy = _pricingPolicyRepository.GetCurrent();
        decimal totalPrice = pricingPolicy.CalculateTotalPrice(trip.Duration, trip.TotalDistanceKilometers);

        trip.Complete(finishedAt, totalPrice);
        user.Charge(totalPrice);
        user.FinishTrip();
        car.CompleteTrip(finishPoint, request.BatteryPercent);

        _tripRepository.Update(trip);
        _userAccountRepository.Update(user);
        _carRepository.Update(car);

        if (_paymentRepository.FindByTripId(trip.Id) is null)
        {
            var payment = new Payment(
                Guid.NewGuid(),
                trip.Id,
                user.Id,
                totalPrice,
                "DemoWallet",
                finishedAt);

            payment.Capture($"demo-payment-{trip.Id:N}", finishedAt);
            _paymentRepository.Add(payment);
        }

        UserProfileDto userProfile = BuildUserProfile(user);
        TripViewDto tripView = BuildTrip(trip);

        return new RentalFinishResultDto(userProfile, tripView);
    }

    public TripViewDto AddRouteCheckpoint(AddRouteCheckpointRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        Trip trip = _tripRepository.FindById(request.TripId)
            ?? throw new EntityNotFoundException("Trip was not found.");

        if (trip.Status is not TripStatus.InProgress)
            throw new BusinessRuleViolationException("Cannot append route to inactive trip.");

        var checkpoint = new GeoPoint(request.Latitude, request.Longitude);
        trip.AddRouteCheckpoint(checkpoint, request.Timestamp);

        Car car = _carRepository.FindById(trip.CarId)
            ?? throw new EntityNotFoundException("Trip car was not found.");

        car.UpdateLocation(checkpoint);
        _tripRepository.Update(trip);
        _carRepository.Update(car);

        return BuildTrip(trip);
    }

    private static UserProfileDto BuildUserProfile(UserAccount user)
    {
        return new UserProfileDto(
            user.Id,
            user.FullName,
            user.PhoneNumber,
            user.Balance,
            user.Status.ToString(),
            user.ActiveTripId is not null);
    }

    private static TripViewDto BuildTrip(Trip trip)
    {
        IReadOnlyCollection<RoutePointDto> route = BuildRoute(trip);

        return new TripViewDto(
            trip.Id,
            trip.UserId,
            trip.CarId,
            trip.Status.ToString(),
            trip.StartedAt.ToUniversalTime().ToString("O"),
            trip.CompletedAt?.ToUniversalTime().ToString("O"),
            trip.TotalPrice,
            trip.TotalDistanceKilometers,
            route);
    }

    private static IReadOnlyCollection<RoutePointDto> BuildRoute(Trip trip)
    {
        var routePoints = new List<RoutePointDto>();

        foreach (RouteCheckpoint checkpoint in trip.RouteCheckpoints)
        {
            routePoints.Add(new RoutePointDto(
                checkpoint.Position.Latitude,
                checkpoint.Position.Longitude,
                checkpoint.Timestamp.ToUniversalTime().ToString("O")));
        }

        return routePoints;
    }
}
