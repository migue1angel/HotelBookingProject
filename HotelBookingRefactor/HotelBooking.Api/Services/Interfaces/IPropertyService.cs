using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto;

namespace HotelBooking.Api.Services.Interfaces;

public interface IPropertyService
{
    Task<Result<Guid>> CreateAsync(CreatePropertyDto createPropertyDto, CancellationToken ct);
    Task<Result<PropertyDetailDto>> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Result<IReadOnlyList<PropertySummaryDto>>> SearchAsync(SearchPropertiesDto searchDto, CancellationToken ct);
}