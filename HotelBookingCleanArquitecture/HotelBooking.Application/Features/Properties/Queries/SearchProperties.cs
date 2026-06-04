using FluentValidation;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Properties.Queries;

// ─── Query ───
public sealed record SearchPropertiesQuery(
    string? City,
    string? Country,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    int? Guests,
    decimal? MaxPricePerNight,
    int Page = 1,
    int PageSize = 20) : IQuery<IReadOnlyList<PropertySummaryResponse>>;

public sealed record PropertySummaryResponse(
    Guid Id,
    string Name,
    string Type,
    string City,
    string Country,
    decimal? AverageRating,
    int TotalReviews,
    decimal? LowestPricePerNight,
    string? MainImageUrl);

// ─── Validator ───
public sealed class SearchPropertiesValidator : AbstractValidator<SearchPropertiesQuery>
{
    public SearchPropertiesValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        When(x => x.CheckIn.HasValue && x.CheckOut.HasValue, () =>
            RuleFor(x => x.CheckOut).GreaterThan(x => x.CheckIn).WithMessage("CheckOut must be after CheckIn."));
    }
}

// ─── Handler ───
public sealed class SearchPropertiesQueryHandler : IQueryHandler<SearchPropertiesQuery, IReadOnlyList<PropertySummaryResponse>>
{
    private readonly IPropertyRepository _properties;

    public SearchPropertiesQueryHandler(IPropertyRepository properties)
    {
        _properties = properties;
    }

    public async Task<Result<IReadOnlyList<PropertySummaryResponse>>> Handle(SearchPropertiesQuery query, CancellationToken ct)
    {
        var filter = new PropertySearchFilter
        {
            City = query.City,
            Country = query.Country,
            CheckIn = query.CheckIn,
            CheckOut = query.CheckOut,
            Guests = query.Guests,
            MaxPricePerNight = query.MaxPricePerNight,
            Page = query.Page,
            PageSize = query.PageSize
        };

        var properties = await _properties.SearchAsync(filter, ct);

        var response = properties.Select(p => new PropertySummaryResponse(
            p.Id,
            p.Name,
            p.Type.ToString(),
            p.Address.City,
            p.Address.Country,
            p.AverageRating,
            p.TotalReviews,
            p.Rooms.Any() ? p.Rooms.Min(r => r.PricePerNight.Amount) : null,
            p.MainImageUrl
        )).ToList();

        return response;
    }
}
