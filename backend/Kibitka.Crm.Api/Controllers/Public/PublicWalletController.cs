using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Public;

[ApiController]
[Route("api/public/wallet")]
public sealed class PublicWalletController : ControllerBase
{
    private readonly WalletApplicationService _walletApplicationService;

    public PublicWalletController(WalletApplicationService walletApplicationService)
    {
        _walletApplicationService = walletApplicationService ?? throw new ArgumentNullException(nameof(walletApplicationService));
    }

    [HttpGet("{userId:guid}")]
    [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
    public ActionResult<UserProfileDto> GetProfile([FromRoute] Guid userId)
    {
        UserProfileDto profile = _walletApplicationService.GetProfile(userId);

        return Ok(profile);
    }

    [HttpPost("top-up")]
    [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
    public ActionResult<UserProfileDto> TopUp([FromBody] TopUpWalletRequest request)
    {
        UserProfileDto profile = _walletApplicationService.TopUp(request);

        return Ok(profile);
    }
}
