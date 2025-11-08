using FarmRegistry.Core.Entities;
using FarmRegistry.Core.Services;
using Microsoft.AspNetCore.Mvc;
using FarmRegistry.Core.DTOs;

namespace FarmRegistry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FarmersController : ControllerBase
{
    private readonly FarmerService _farmerService;

    public FarmersController(FarmerService farmerService)
    {
        _farmerService = farmerService;
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddFarmer([FromBody] AddFarmerDto request)
    {
        await _farmerService.AddAsync(request);
        return Ok("Farmer added successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllFarmers()
    {
        var farmers = await _farmerService.GetAllAsync();
        return Ok(farmers);
    }
    // update farmers details
    [HttpPut("update")]
    public async Task<IActionResult> UpdateFarmer([FromBody] UpdateFarmerDto dto)
    {
        if (dto == null)
            return BadRequest("Farmer data is required.");
       
        var result = await _farmerService.UpdateFarmerAsync(dto);

        if (!result)
            return NotFound("Farmer not found.");

        return Ok("Farmer details updated successfully.");
    }
}
