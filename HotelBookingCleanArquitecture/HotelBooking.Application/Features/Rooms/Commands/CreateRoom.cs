using FluentValidation;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Application.Features.Rooms.Commands;

public sealed record CreateRoomCommand(
    Guid PropertyId,
    Guid RequestingUserId,
    string Name,
    string Description,
    int MaxGuests,
    decimal PricePerNight,
    string Currency = "USD") : ICommand<Guid>;

public sealed class CreateRoomValidator : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.MaxGuests).InclusiveBetween(1, 20);
        RuleFor(x => x.PricePerNight).GreaterThan(0).LessThan(100_000);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
    }
}

public sealed class CreateRoomCommandHandler : ICommandHandler<CreateRoomCommand, Guid>
{
    private readonly IPropertyRepository _properties;
    private readonly IRoomRepository _rooms;
    private readonly IUnitOfWork _uow;

    public CreateRoomCommandHandler(IPropertyRepository properties, IRoomRepository rooms, IUnitOfWork uow)
    {
        _properties = properties;
        _rooms = rooms;
        _uow = uow;
    }

    public async Task<Result<Guid>> Handle(CreateRoomCommand cmd, CancellationToken ct)
    {
        var property = await _properties.GetByIdAsync(cmd.PropertyId, ct);
        if (property is null)
            return Result.Failure<Guid>(PropertyErrors.NotFound);

        if (!property.IsOwnedBy(cmd.RequestingUserId))
            return Result.Failure<Guid>(PropertyErrors.NotOwnedByUser);

        var moneyResult = Money.Create(cmd.PricePerNight, cmd.Currency);
        if (moneyResult.IsFailure)
            return Result.Failure<Guid>(moneyResult.Error);

        var roomResult = Room.Create(cmd.PropertyId, cmd.Name, cmd.Description, cmd.MaxGuests, moneyResult.Value);
        if (roomResult.IsFailure)
            return Result.Failure<Guid>(roomResult.Error);

        _rooms.Add(roomResult.Value);
        await _uow.SaveChangesAsync(ct);

        return roomResult.Value.Id;
    }
}
