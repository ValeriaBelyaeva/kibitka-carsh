using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.Exceptions;

namespace Kibitka.Crm.Application.Services;

public sealed class BookingApplicationService
{
    private const decimal MinStartBalance = 150m;
    private readonly IUserAccountRepository _userAccountRepository;
    private readonly IDriverProfileRepository _driverProfileRepository;
    private readonly ICarRepository _carRepository;
    private readonly ITripRepository _tripRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IBookingHoldStore _bookingHoldStore;
    private readonly IClock _clock;

    public BookingApplicationService(
        IUserAccountRepository userAccountRepository,
        IDriverProfileRepository driverProfileRepository,
        ICarRepository carRepository,
        ITripRepository tripRepository,
        IBookingRepository bookingRepository,
        IBookingHoldStore bookingHoldStore,
        IClock clock)
    {
        _userAccountRepository = userAccountRepository ?? throw new ArgumentNullException(nameof(userAccountRepository));
        _driverProfileRepository = driverProfileRepository ?? throw new ArgumentNullException(nameof(driverProfileRepository));
        _carRepository = carRepository ?? throw new ArgumentNullException(nameof(carRepository));
        _tripRepository = tripRepository ?? throw new ArgumentNullException(nameof(tripRepository));
        _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
        _bookingHoldStore = bookingHoldStore ?? throw new ArgumentNullException(nameof(bookingHoldStore));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public BookingViewDto CreateBooking(CreateBookingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        DateTimeOffset now = _clock.GetUtcNow();
        ExpireExpiredBookings(now);

        UserAccount user = _userAccountRepository.FindById(request.UserId)
            ?? throw new EntityNotFoundException("User was not found.");

        DriverProfile profile = _driverProfileRepository.FindByUserId(user.Id)
            ?? throw new BusinessRuleViolationException("Driver profile was not found.");

        profile.EnsureVerified(DateOnly.FromDateTime(now.UtcDateTime));
        user.EnsureCanStartTrip(MinStartBalance);

        Trip? activeTrip = _tripRepository.FindActiveByUserId(user.Id);

        if (activeTrip is not null)
            throw new BusinessRuleViolationException("User already has an active trip.");

        Booking? activeBooking = _bookingRepository.FindActiveByUserId(user.Id, now);

        if (activeBooking is not null)
            throw new BusinessRuleViolationException("User already has an active booking.");

        Car car = _carRepository.FindById(request.CarId)
            ?? throw new EntityNotFoundException("Car was not found.");

        if (_bookingHoldStore.IsHeldByAnotherUser(car.Id, user.Id))
            throw new BusinessRuleViolationException("Car is temporarily held by another user.");

        Guid bookingId = Guid.NewGuid();

        TimeSpan bookingTtl = GetBookingTtl();

        if (!_bookingHoldStore.TryHoldCar(car.Id, user.Id, bookingId, bookingTtl))
            throw new BusinessRuleViolationException("Car is temporarily held by another user.");

        try
        {
            car.Reserve(user.Id);
            var booking = new Booking(bookingId, user.Id, car.Id, now, now.Add(bookingTtl));
            _bookingRepository.Add(booking);

            return BuildBooking(booking);
        }
        catch
        {
            _bookingHoldStore.ReleaseCar(car.Id, bookingId);
            throw;
        }
    }

    public BookingViewDto? FindActiveBooking(Guid userId)
    {
        DateTimeOffset now = _clock.GetUtcNow();
        ExpireExpiredBookings(now);

        Booking? booking = _bookingRepository.FindActiveByUserId(userId, now);
        return booking is null ? null : BuildBooking(booking);
    }

    public BookingViewDto CancelBooking(CancelBookingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        DateTimeOffset now = _clock.GetUtcNow();
        ExpireExpiredBookings(now);

        Booking booking = _bookingRepository.FindById(request.BookingId)
            ?? throw new EntityNotFoundException("Booking was not found.");

        if (booking.UserId != request.UserId)
            throw new BusinessRuleViolationException("Booking does not belong to this user.");

        booking.Cancel(now);
        _bookingHoldStore.ReleaseCar(booking.CarId, booking.Id);
        _bookingRepository.Update(booking);
        ReleaseReservedCar(booking);

        return BuildBooking(booking);
    }

    public IReadOnlyCollection<CrmBookingDto> GetBookings()
    {
        ExpireExpiredBookings(_clock.GetUtcNow());
        return _bookingRepository.GetAll().Select(BuildCrmBooking).ToList();
    }

    public void ExpireExpiredBookings(DateTimeOffset now)
    {
        foreach (Booking booking in _bookingRepository.GetAll())
        {
            if (booking.Status is BookingStatus.Active && booking.ExpiresAt <= now)
            {
                booking.Expire(now);
                _bookingHoldStore.ReleaseCar(booking.CarId, booking.Id);
                _bookingRepository.Update(booking);
                ReleaseReservedCar(booking);
            }
        }
    }

    private void ReleaseReservedCar(Booking booking)
    {
        Car? car = _carRepository.FindById(booking.CarId);

        if (car?.Status is CarStatus.Reserved && car.AssignedUserId == booking.UserId)
        {
            car.SetAvailable(car.Location, car.BatteryPercent);
            _carRepository.Update(car);
        }
    }

    private BookingViewDto BuildBooking(Booking booking)
    {
        TimeSpan? ttl = _bookingHoldStore.GetRemainingTtl(booking.CarId);
        int remainingTtlSeconds = Math.Max(0, (int)Math.Round((ttl ?? (booking.ExpiresAt - _clock.GetUtcNow())).TotalSeconds));

        return new BookingViewDto(
            booking.Id,
            booking.UserId,
            booking.CarId,
            booking.Status.ToString(),
            booking.CreatedAt.ToUniversalTime().ToString("O"),
            booking.ExpiresAt.ToUniversalTime().ToString("O"),
            booking.ConfirmedAt?.ToUniversalTime().ToString("O"),
            booking.CancelledAt?.ToUniversalTime().ToString("O"),
            remainingTtlSeconds);
    }

    private static CrmBookingDto BuildCrmBooking(Booking booking)
    {
        return new CrmBookingDto(
            booking.Id,
            booking.UserId,
            booking.CarId,
            booking.Status.ToString(),
            booking.CreatedAt.ToUniversalTime().ToString("O"),
            booking.ExpiresAt.ToUniversalTime().ToString("O"),
            booking.ConfirmedAt?.ToUniversalTime().ToString("O"),
            booking.CancelledAt?.ToUniversalTime().ToString("O"));
    }

    private static TimeSpan GetBookingTtl()
    {
        string? configuredTtlMinutes = Environment.GetEnvironmentVariable("Redis__BookingHoldTtlMinutes");

        if (int.TryParse(configuredTtlMinutes, out int ttlMinutes) && ttlMinutes > 0)
            return TimeSpan.FromMinutes(ttlMinutes);

        return TimeSpan.FromMinutes(10);
    }
}
