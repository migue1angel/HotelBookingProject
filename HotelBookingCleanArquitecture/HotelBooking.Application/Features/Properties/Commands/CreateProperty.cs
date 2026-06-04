using FluentValidation;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Application.Features.Properties.Commands;

public sealed record CreatePropertyCommand(
    Guid HostId,
    string Name,
    string Description,
    PropertyType Type,
    string Street,
    string City,
    string State,
    string Country,
    string ZipCode) : ICommand<Guid>;

public sealed class CreatePropertyValidator : AbstractValidator<CreatePropertyCommand>
{
    public CreatePropertyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(50).MaximumLength(2000);
        RuleFor(x => x.Street).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.Country).NotEmpty().Length(2).WithMessage("Country must be a 2-letter ISO code.");
        RuleFor(x => x.ZipCode).NotEmpty();
    }
}

public sealed class CreatePropertyCommandHandler : ICommandHandler<CreatePropertyCommand, Guid>
{
    private readonly IPropertyRepository _properties;
    private readonly IUnitOfWork _uow;

    public CreatePropertyCommandHandler(IPropertyRepository properties, IUnitOfWork uow)
    {
        _properties = properties;
        _uow = uow;
    }

    public async Task<Result<Guid>> Handle(CreatePropertyCommand cmd, CancellationToken ct)
    {
        var addressResult = Address.Create(cmd.Street, cmd.City, cmd.State, cmd.Country, cmd.ZipCode);
        if (addressResult.IsFailure)
            return Result.Failure<Guid>(addressResult.Error);

        var propertyResult = Property.Create(cmd.HostId, cmd.Name, cmd.Description, cmd.Type, addressResult.Value);
        if (propertyResult.IsFailure)
            return Result.Failure<Guid>(propertyResult.Error);

        _properties.Add(propertyResult.Value);
        await _uow.SaveChangesAsync(ct);

        return propertyResult.Value.Id;
    }
}
