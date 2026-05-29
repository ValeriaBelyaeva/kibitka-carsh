using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Exceptions;

namespace Kibitka.Crm.Application.Services;

public sealed class AuthApplicationService
{
    private const string DemoPhoneNumber = "+79990000000";
    private const string DemoPinCode = "0000";
    private const string DefaultPinCode = "1234";

    private readonly IUserAccountRepository _userAccountRepository;
    private readonly ITripRepository _tripRepository;
    private readonly IPricingPolicyRepository _pricingPolicyRepository;
    private readonly IClock _clock;

    public AuthApplicationService(
        IUserAccountRepository userAccountRepository,
        ITripRepository tripRepository,
        IPricingPolicyRepository pricingPolicyRepository,
        IClock clock)
    {
        _userAccountRepository = userAccountRepository ?? throw new ArgumentNullException(nameof(userAccountRepository));
        _tripRepository = tripRepository ?? throw new ArgumentNullException(nameof(tripRepository));
        _pricingPolicyRepository = pricingPolicyRepository ?? throw new ArgumentNullException(nameof(pricingPolicyRepository));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public AuthSessionDto LoginDemoAccount()
    {
        UserAccount demoUser = _userAccountRepository.FindByPhoneNumber(DemoPhoneNumber)
            ?? throw new EntityNotFoundException("Demo user was not found.");

        return BuildSession(demoUser);
    }

    public AuthSessionDto Login(LoginRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            throw new ArgumentException("Phone number is empty.", nameof(request));

        if (string.IsNullOrWhiteSpace(request.PinCode))
            throw new ArgumentException("Pin code is empty.", nameof(request));

        UserAccount user = _userAccountRepository.FindByPhoneNumber(request.PhoneNumber)
            ?? throw new EntityNotFoundException("User with requested phone number was not found.");

        if (!IsPinCodeValid(user.PhoneNumber, request.PinCode))
            throw new BusinessRuleViolationException("Invalid phone number or pin code.");

        return BuildSession(user);
    }

    private AuthSessionDto BuildSession(UserAccount user)
    {
        if (user is null)
            throw new ArgumentNullException(nameof(user));

        Trip? activeTrip = _tripRepository.FindActiveByUserId(user.Id);
        PricingPolicy pricingPolicy = _pricingPolicyRepository.GetCurrent();
        string accessToken = $"kibitka-{user.Id:N}-{_clock.GetUtcNow().ToUnixTimeSeconds()}";

        UserProfileDto userProfile = BuildUserProfile(user);
        PricingViewDto pricing = BuildPricing(pricingPolicy);
        TripViewDto? trip = activeTrip is null ? null : BuildTrip(activeTrip);

        return new AuthSessionDto(accessToken, userProfile, pricing, trip);
    }

    private static bool IsPinCodeValid(string phoneNumber, string pinCode)
    {
        if (phoneNumber.Equals(DemoPhoneNumber, StringComparison.OrdinalIgnoreCase))
            return pinCode.Equals(DemoPinCode, StringComparison.Ordinal);

        return pinCode.Equals(DefaultPinCode, StringComparison.Ordinal);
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

    private static PricingViewDto BuildPricing(PricingPolicy pricingPolicy)
    {
        return new PricingViewDto(
            pricingPolicy.UnlockFee,
            pricingPolicy.MinuteFee,
            pricingPolicy.KilometerFee,
            pricingPolicy.HourFee);
    }

    private static TripViewDto BuildTrip(Trip trip)
    {
        var routePoints = new List<RoutePointDto>();

        foreach (RouteCheckpoint checkpoint in trip.RouteCheckpoints)
        {
            routePoints.Add(new RoutePointDto(
                checkpoint.Position.Latitude,
                checkpoint.Position.Longitude,
                checkpoint.Timestamp.ToUniversalTime().ToString("O")));
        }

        return new TripViewDto(
            trip.Id,
            trip.UserId,
            trip.CarId,
            trip.Status.ToString(),
            trip.StartedAt.ToUniversalTime().ToString("O"),
            trip.CompletedAt?.ToUniversalTime().ToString("O"),
            trip.TotalPrice,
            trip.TotalDistanceKilometers,
            routePoints);
    }
}
