using HotelBooking.Api.Models.Dto;
using HotelBooking.Api.Models.Errors;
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
        var result = await _propertyService.CreateAsync(createPropertyDto, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value })
            : result.Error.Code switch
            {
                var code when code == PropertyErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == UserErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code.StartsWith("Validation.", StringComparison.Ordinal) => BadRequest(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _propertyService.GetByIdAsync(id, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.Code switch
            {
                var code when code == PropertyErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchPropertiesDto searchDto, CancellationToken ct)
    {
        var result = await _propertyService.SearchAsync(searchDto, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.Code switch
            {
                var code when code == PropertyErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
    }
}