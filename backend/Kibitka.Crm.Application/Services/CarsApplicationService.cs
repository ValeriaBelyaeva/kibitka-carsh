using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Exceptions;
using Kibitka.Crm.Domain.Entities;

namespace Kibitka.Crm.Application.Services;

public sealed class CarsApplicationService
{
    private readonly ICarRepository _carRepository;

    public CarsApplicationService(ICarRepository carRepository)
    {
        _carRepository = carRepository ?? throw new ArgumentNullException(nameof(carRepository));
    }

    public IReadOnlyCollection<CarCardDto> GetAvailableCars()
    {
        IReadOnlyCollection<Car> cars = _carRepository.FindAvailableCars();
        return BuildCars(cars);
    }

    public IReadOnlyCollection<CarCardDto> GetAllCars()
    {
        IReadOnlyCollection<Car> cars = _carRepository.GetAll();
        return BuildCars(cars);
    }

    public CarCardDto GetCar(Guid carId)
    {
        Car car = _carRepository.FindById(carId)
            ?? throw new EntityNotFoundException("Car was not found.");

        return BuildCar(car);
    }

    private static IReadOnlyCollection<CarCardDto> BuildCars(IReadOnlyCollection<Car> cars)
    {
        var result = new List<CarCardDto>();

        foreach (Car car in cars)
        {
            result.Add(BuildCar(car));
        }

        return result;
    }

    private static CarCardDto BuildCar(Car car)
    {
        return new CarCardDto(
            car.Id,
            car.DisplayName,
            car.PlateNumber,
            car.AccentColor,
            car.BatteryPercent,
            car.Status.ToString(),
            car.Location.Latitude,
            car.Location.Longitude);
    }
}
