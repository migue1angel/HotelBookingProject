using FluentValidation;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Application.Abstractions.Payment;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Payments.Commands;

public sealed record ProcessPaymentCommand(
    Guid BookingId,
    Guid RequestingUserId,
    string? PaymentMethodToken) : ICommand<ProcessPaymentResponse>;

public sealed record ProcessPaymentResponse(Guid PaymentId, string Status, string? ExternalPaymentId);

public sealed class ProcessPaymentValidator : AbstractValidator<ProcessPaymentCommand>
{
    public ProcessPaymentValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.RequestingUserId).NotEmpty();
    }
}

public sealed class ProcessPaymentCommandHandler : ICommandHandler<ProcessPaymentCommand, ProcessPaymentResponse>
{
    private readonly IBookingRepository _bookings;
    private readonly IPaymentRepository _payments;
    private readonly IPaymentGateway _gateway;
    private readonly IUnitOfWork _uow;

    public ProcessPaymentCommandHandler(
        IBookingRepository bookings,
        IPaymentRepository payments,
        IPaymentGateway gateway,
        IUnitOfWork uow)
    {
        _bookings = bookings;
        _payments = payments;
        _gateway = gateway;
        _uow = uow;
    }

    public async Task<Result<ProcessPaymentResponse>> Handle(ProcessPaymentCommand cmd, CancellationToken ct)
    {
        var booking = await _bookings.GetByIdAsync(cmd.BookingId, ct);
        if (booking is null)
            return Result.Failure<ProcessPaymentResponse>(BookingErrors.NotFound);

        if (booking.GuestId != cmd.RequestingUserId)
            return Result.Failure<ProcessPaymentResponse>(BookingErrors.NotAuthorized);

        // Check for existing payment
        var existingPayment = await _payments.GetByBookingIdAsync(cmd.BookingId, ct);
        if (existingPayment is not null)
            return Result.Failure<ProcessPaymentResponse>(PaymentErrors.CannotProcessNonPending);

        var payment = Payment.Create(booking.Id, booking.TotalAmount);
        _payments.Add(payment);

        var gatewayResult = await _gateway.ProcessPaymentAsync(new PaymentRequest(
            booking.Id,
            booking.TotalAmount.Amount,
            booking.TotalAmount.Currency,
            cmd.PaymentMethodToken), ct);

        if (gatewayResult.IsSuccess)
        {
            payment.MarkAsSucceeded(gatewayResult.ExternalPaymentId!);
            booking.Confirm();
            _bookings.Update(booking);
        }
        else
        {
            payment.MarkAsFailed(gatewayResult.ErrorMessage ?? "Unknown error");
        }

        _payments.Update(payment);
        await _uow.SaveChangesAsync(ct);

        return new ProcessPaymentResponse(payment.Id, payment.Status.ToString(), payment.ExternalPaymentId);
    }
}
