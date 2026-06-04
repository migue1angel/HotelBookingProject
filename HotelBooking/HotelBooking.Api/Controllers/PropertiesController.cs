using HotelBooking.Api.Models.Dto;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePropertyDto createPropertyDto, CancellationToken ct)
    {
        var propertyId = await _propertyService.CreateAsync(createPropertyDto, ct);
        return CreatedAtAction(nameof(GetById), new { id = propertyId }, "Property created successfully.");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var property = await _propertyService.GetByIdAsync(id, ct);
        return Ok(property);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchPropertiesDto searchDto, CancellationToken ct)
    {
        var properties = await _propertyService.SearchAsync(searchDto, ct);
        return Ok(properties);
    }
}