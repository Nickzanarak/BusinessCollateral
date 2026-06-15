using BusinessCollateral.Api.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessCollateral.Api.Presentation.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly UserUseCases _userUseCases;

    public UserController(UserUseCases userUseCases)
    {
        _userUseCases = userUseCases;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userUseCases.GetAllAsync();
        return Ok(users);
    }
}