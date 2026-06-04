// using HotelBooking.API.Extensions;
using HotelBooking.API.Middleware;
using HotelBooking.Application;
using HotelBooking.Infrastructure;
// using Serilog;

// Log.Logger = new LoggerConfiguration()
//     .WriteTo.Console()
//     .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // builder.Host.UseSerilog((ctx, lc) => lc
    //     .WriteTo.Console()
    //     .WriteTo.File("logs/hotelbooking-.log", rollingInterval: RollingInterval.Day)
    //     .ReadFrom.Configuration(ctx.Configuration));

    builder.Services.AddControllers();
    // builder.Services.AddSwaggerWithJwt();

    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    var app = builder.Build();

    app.UseMiddleware<ExceptionHandlingMiddleware>();
    // if (app.Environment.IsDevelopment())
    // {
    //     app.UseSwaggerWithUi();
    // }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    // Log.Fatal(ex, "STARTUP ERROR: {Message}", ex.Message);
    Console.WriteLine($"STARTUP ERROR: {ex.Message}");
}
finally
{
    // Log.CloseAndFlush();
}

public partial class Program
{
}