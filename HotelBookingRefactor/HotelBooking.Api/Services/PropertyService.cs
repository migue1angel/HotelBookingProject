using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto;
using HotelBooking.Api.Models.Errors;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class PropertyService(AppDbContext dbContext) : IPropertyService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<Result<Guid>> CreateAsync(CreatePropertyDto createPropertyDto, CancellationToken ct)
    {
        if (createPropertyDto.HostId == null || createPropertyDto.HostId == Guid.Empty)
        {
            return Result.Failure<Guid>(Error.Validation(nameof(createPropertyDto.HostId), "Host ID is required and must be a valid GUID."));
        }
        if (string.IsNullOrWhiteSpace(createPropertyDto.Name))
        {
            return Result.Failure<Guid>(PropertyErrors.InvalidName);
        }

        if (string.IsNullOrWhiteSpace(createPropertyDto.Description))
        {
            return Result.Failure<Guid>(PropertyErrors.InvalidDescription);
        }

        if (createPropertyDto.Description.Trim().Length < 50)
        {
            return Result.Failure<Guid>(PropertyErrors.DescriptionTooShort);
        }

        if (string.IsNullOrWhiteSpace(createPropertyDto.Address))
        {
            return Result.Failure<Guid>(Error.Validation(nameof(createPropertyDto.Address), "Property address is required."));
        }

        var hostExists = await _dbContext.Users.AnyAsync(user => user.Id == createPropertyDto.HostId.Value, ct);
        if (!hostExists)
        {
            return Result.Failure<Guid>(UserErrors.NotFound);
        }

        var property = new Property(
            createPropertyDto.HostId.Value,
            createPropertyDto.Name.Trim(),
            createPropertyDto.Description.Trim(),
            createPropertyDto.Type,
            createPropertyDto.Address.Trim(),
            createPropertyDto.Status,
            string.IsNullOrWhiteSpace(createPropertyDto.MainImageUrl) ? null : createPropertyDto.MainImageUrl.Trim());

        _dbContext.Properties.Add(property);
        await _dbContext.SaveChangesAsync(ct);

        return Result.Success(property.Id);
    }

    public async Task<Result<PropertyDetailDto>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var property = await _dbContext.Properties
            .Include(p => p.Host)
            .Include(p => p.Rooms)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (property is null)
        {
            return Result.Failure<PropertyDetailDto>(PropertyErrors.NotFound);
        }

        return Result.Success(MapToDetailDto(property));
    }

    public async Task<Result<IReadOnlyList<PropertySummaryDto>>> SearchAsync(SearchPropertiesDto searchDto, CancellationToken ct)
    {
        var query = _dbContext.Properties
            .Include(p => p.Rooms)
            .AsQueryable();

        // Filter by address
        if (!string.IsNullOrWhiteSpace(searchDto.Address))
        {
            query = query.Where(p => p.Address.Contains(searchDto.Address));
        }

        // Filter by active status
        query = query.Where(p => p.Status == Models.Enums.PropertyStatus.Active);

        // Filter by price (lowest room price)
        if (searchDto.MaxPricePerNight.HasValue)
        {
            query = query.Where(p => p.Rooms.Any(r => r.PricePerNight <= searchDto.MaxPricePerNight.Value));
        }

        // Filter by guest capacity
        if (searchDto.Guests > 0)
        {
            query = query.Where(p => p.Rooms.Any(r => r.MaxGuests >= searchDto.Guests));
        }

        // Pagination
        var skip = (searchDto.Page - 1) * searchDto.PageSize;
        var properties = await query
            .Skip(skip)
            .Take(searchDto.PageSize)
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<PropertySummaryDto>>(properties
            .Select(MapToSummaryDto)
            .ToList());
    }

    private static PropertyDetailDto MapToDetailDto(Property property) => new(
        property.Id,
        property.Name,
        property.Description,
        property.Type.ToString(),
        property.Status.ToString(),
        property.MainImageUrl,
        property.AverageRating,
        property.TotalReviews,
        property.Address,
        new HostDto(
            property.Host.Id,
            property.Host.FirstName,
            property.Host.LastName,
            property.Host.ProfilePictureUrl),
        property.Rooms
            .Select(r => new RoomSummaryDto(
                r.Id,
                r.Name,
                r.MaxGuests,
                r.PricePerNight,
                r.Status.ToString()))
            .ToList());

    private static PropertySummaryDto MapToSummaryDto(Property property) => new(
        property.Id,
        property.Name,
        property.Type.ToString(),
        property.Address,
        property.AverageRating,
        property.TotalReviews,
        property.Rooms.Any() ? property.Rooms.Min(r => r.PricePerNight) : null,
        property.MainImageUrl);
}