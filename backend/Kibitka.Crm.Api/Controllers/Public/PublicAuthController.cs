using Kibitka.Crm.Application.Dto.Public;
using Kibitka.Crm.Application.Requests;
using Kibitka.Crm.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kibitka.Crm.Api.Controllers.Public;

[ApiController]
[Route("api/public/auth")]
public sealed class PublicAuthController : ControllerBase
{
    private readonly AuthApplicationService _authApplicationService;

    public PublicAuthController(AuthApplicationService authApplicationService)
    {
        _authApplicationService = authApplicationService ?? throw new ArgumentNullException(nameof(authApplicationService));
    }

    [HttpPost("demo-login")]
    [ProducesResponseType<AuthSessionDto>(StatusCodes.Status200OK)]
    public ActionResult<AuthSessionDto> LoginDemoAccount()
    {
        AuthSessionDto session = _authApplicationService.LoginDemoAccount();

        return Ok(session);
    }

    [HttpPost("login")]
    [ProducesResponseType<AuthSessionDto>(StatusCodes.Status200OK)]
    public ActionResult<AuthSessionDto> Login([FromBody] LoginRequest request)
    {
        AuthSessionDto session = _authApplicationService.Login(request);

        return Ok(session);
    }
}
