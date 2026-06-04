using HotelBooking.Domain.Primitives;
using MediatR;

namespace HotelBooking.Application.Abstractions.Messaging;

/// <summary>
/// Marker interfaces para CQRS.
/// ICommand: cambia estado. IQuery: solo lee.
/// Compatible con MediatR 14.x.
/// </summary>
public interface ICommand : IRequest<Result>;
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;

public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;

public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>;

public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;
