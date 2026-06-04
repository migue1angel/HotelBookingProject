using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace HotelBooking.Application.Common.Behaviors;

/// <summary>
/// Loguea todas las requests con su duracion. 
/// Genera warning si tarda mas de 500ms.
/// Compatible con MediatR 14.x.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("Handling {RequestName}", requestName);

        var sw = Stopwatch.StartNew();

        // MediatR 14.x: next() requiere pasar cancellationToken
        var response = await next(cancellationToken);

        sw.Stop();

        if (sw.ElapsedMilliseconds > 500)
            _logger.LogWarning("[SLOW] {RequestName} took {Ms}ms", requestName, sw.ElapsedMilliseconds);
        else
            _logger.LogInformation("{RequestName} completed in {Ms}ms", requestName, sw.ElapsedMilliseconds);

        return response;
    }
}
