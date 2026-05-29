using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Public;

[ApiController]
[Route("api/public/cars")]
public sealed class PublicCarsController : ControllerBase
{
    private readonly CarsApplicationService _carsApplicationService;

    public PublicCarsController(CarsApplicationService carsApplicationService)
    {
        _carsApplicationService = carsApplicationService ?? throw new ArgumentNullException(nameof(carsApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CarCardDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CarCardDto>> GetCars([FromQuery] bool includeUnavailable = false)
    {
        IReadOnlyCollection<CarCardDto> cars = includeUnavailable
            ? _carsApplicationService.GetAllCars()
            : _carsApplicationService.GetAvailableCars();

        return Ok(cars);
    }

    [HttpGet("{carId:guid}")]
    [ProducesResponseType<CarCardDto>(StatusCodes.Status200OK)]
    public ActionResult<CarCardDto> GetCar([FromRoute] Guid carId)
    {
        CarCardDto car = _carsApplicationService.GetCar(carId);

        return Ok(car);
    }
}
