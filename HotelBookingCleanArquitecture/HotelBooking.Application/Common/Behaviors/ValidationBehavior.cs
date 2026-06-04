using FluentValidation;
using HotelBooking.Domain.Primitives;
using MediatR;

namespace HotelBooking.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior que ejecuta FluentValidation antes de cada handler.
/// Si la validacion falla retorna Result.Failure sin llegar al handler.
/// Compatible con FluentValidation 12.x y MediatR 14.x.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count == 0)
            return await next(cancellationToken);

        var firstError = Error.Validation(failures[0].PropertyName, failures[0].ErrorMessage);

        var responseType = typeof(TResponse);

        if (responseType == typeof(Result))
            return (TResponse)(object)Result.Failure(firstError);

        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var valueType = responseType.GetGenericArguments()[0];
            var failureMethod = typeof(Result)
                .GetMethod(nameof(Result.Failure))!
                .MakeGenericMethod(valueType);
            return (TResponse)failureMethod.Invoke(null, [firstError])!;
        }

        throw new ValidationException(failures);
    }
}
