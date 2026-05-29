using Kibitka.Crm.Application.Dto.Crm;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Crm;

[ApiController]
[Route("api/crm/driver-profiles")]
public sealed class CrmDriverProfilesController : ControllerBase
{
    private readonly DriverProfilesApplicationService _driverProfilesApplicationService;

    public CrmDriverProfilesController(DriverProfilesApplicationService driverProfilesApplicationService)
    {
        _driverProfilesApplicationService = driverProfilesApplicationService ?? throw new ArgumentNullException(nameof(driverProfilesApplicationService));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CrmDriverProfileDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<CrmDriverProfileDto>> GetProfiles()
    {
        IReadOnlyCollection<CrmDriverProfileDto> profiles = _driverProfilesApplicationService.GetProfiles();

        return Ok(profiles);
    }

    [HttpGet("{profileId:guid}")]
    [ProducesResponseType<CrmDriverProfileDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmDriverProfileDto> GetProfile([FromRoute] Guid profileId)
    {
        CrmDriverProfileDto profile = _driverProfilesApplicationService.GetProfile(profileId);

        return Ok(profile);
    }

    [HttpPost]
    [ProducesResponseType<CrmDriverProfileDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmDriverProfileDto> CreateProfile([FromBody] CreateDriverProfileRequest request)
    {
        CrmDriverProfileDto profile = _driverProfilesApplicationService.CreateProfile(request);

        return Ok(profile);
    }

    [HttpPut("{profileId:guid}")]
    [ProducesResponseType<CrmDriverProfileDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmDriverProfileDto> UpdateProfile(
        [FromRoute] Guid profileId,
        [FromBody] UpdateDriverProfileRequest request)
    {
        CrmDriverProfileDto profile = _driverProfilesApplicationService.UpdateProfile(profileId, request);

        return Ok(profile);
    }

    [HttpPost("{profileId:guid}/verify")]
    [ProducesResponseType<CrmDriverProfileDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmDriverProfileDto> VerifyProfile([FromRoute] Guid profileId)
    {
        CrmDriverProfileDto profile = _driverProfilesApplicationService.VerifyProfile(profileId);

        return Ok(profile);
    }

    [HttpPost("{profileId:guid}/reject")]
    [ProducesResponseType<CrmDriverProfileDto>(StatusCodes.Status200OK)]
    public ActionResult<CrmDriverProfileDto> RejectProfile(
        [FromRoute] Guid profileId,
        [FromBody] RejectDriverProfileRequest request)
    {
        CrmDriverProfileDto profile = _driverProfilesApplicationService.RejectProfile(profileId, request);

        return Ok(profile);
    }
}
