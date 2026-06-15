using BusinessCollateral.Api.Application.UseCases;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BusinessCollateral.Api.Presentation.Controllers;

[ApiController]
[Route("api/master")]
[Authorize] 
public class MasterController : ControllerBase
{
    private readonly MasterUseCases _masterUseCases;

    public MasterController(MasterUseCases masterUseCases)
    {
        _masterUseCases = masterUseCases;
    }

    [HttpGet("branches")]
    public async Task<IActionResult> GetBranches()
    {
        var branches = await _masterUseCases.GetBranchesAsync();
        return Ok(branches);
    }

    [HttpGet("prefixes")]
    public async Task<IActionResult> GetPrefixes()
    {
        var prefixes = await _masterUseCases.GetPrefixesAsync();
        return Ok(prefixes);
    }

    [HttpGet("person-types")]
    public async Task<IActionResult> GetPersonTypes()
    {
        var personTypes = await _masterUseCases.GetPersonTypesAsync();
        return Ok(personTypes);
    }

    [HttpGet("deposit-account-types")]
    public async Task<IActionResult> GetDepositAccountTypes()
    {
        var depositAccountTypes = await _masterUseCases.GetDepositAccountTypesAsync();
        return Ok(depositAccountTypes);
    }
}