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
}
