using HotelBooking.Api.Models.Dto;

namespace HotelBooking.Api.Services.Interfaces;

public interface IPropertyService
{
    Task<Guid> CreateAsync(CreatePropertyDto createPropertyDto, CancellationToken ct);
    Task<PropertyDetailDto> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<PropertySummaryDto>> SearchAsync(SearchPropertiesDto searchDto, CancellationToken ct);
}