using BusinessCollateral.Api.Application.DTOs;
using BusinessCollateral.Api.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace BusinessCollateral.Api.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthUseCases _authUseCases;

    public AuthController(AuthUseCases authUseCases)
    {
        _authUseCases = authUseCases;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authUseCases.LoginAsync(request);

        if (result == null)
            return Unauthorized(new { message = "Username หรือ Password ไม่ถูกต้อง" });

        return Ok(result);
    }
}