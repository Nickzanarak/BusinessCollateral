using System.Security.Claims;
using BusinessCollateral.Api.Application.DTOs;
using BusinessCollateral.Api.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessCollateral.Api.Presentation.Controllers;

[ApiController]
[Route("api/contracts")]
[Authorize]
public class ContractController : ControllerBase
{
    private readonly ContractUseCases _contractUseCases;


    public ContractController(ContractUseCases contractUseCases)
    {
        _contractUseCases = contractUseCases;
    }


    [HttpPost]
    public async Task<IActionResult> CreateContract([FromBody] CreateContractRequest request)
    {
        // ดึง user id ออกจาก token ของคนที่ login อยู่
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentUserId = int.Parse(userIdText!);

        // ส่งให้ UseCases ทำงาน
        try
        {
            var contractId = await _contractUseCases.CreateContractAsync(request, currentUserId);
            return Ok(new { contractId });
        }
        catch (ArgumentException ex)
        {
            // ข้อมูลผิดกฎธุรกิจ  400 พร้อมข้อความ
            return BadRequest(new { message = ex.Message });
        }

    }


    //ขอรายการสัญญาทั้งหมด
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contracts = await _contractUseCases.GetAllAsync();
        return Ok(contracts);
    }


    //ดึงสัญญา 1 ฉบับ (ฉบับตาม id)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var contract = await _contractUseCases.GetByIdAsync(id);
        if (contract == null)
            return NotFound(new { message = "ไม่พบสัญญา" });
        return Ok(contract);
    }
    

    //ลบสัญญา 1 ฉบับ (ฉบับตาม id)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _contractUseCases.DeleteAsync(id);
        return NoContent();
    }
}