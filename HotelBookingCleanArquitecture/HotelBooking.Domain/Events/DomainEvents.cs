using HotelBooking.Domain.Primitives;
using MediatR;

namespace HotelBooking.Domain.Events;

// Los domain events implementan tanto IDomainEvent (nuestro contrato)
// como INotification (contrato de MediatR) directamente.
// MediatR.Contracts solo trae la interfaz — sin dependencia de infraestructura.

// ─────────────────── USER EVENTS ───────────────────

public sealed record UserRegisteredDomainEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    Guid UserId,
    string Email) : IDomainEvent, INotification;

// ─────────────────── PROPERTY EVENTS ───────────────────

public sealed record PropertyCreatedDomainEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    Guid PropertyId,
    Guid HostId) : IDomainEvent, INotification;

// ─────────────────── BOOKING EVENTS ───────────────────

public sealed record BookingCreatedDomainEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    Guid BookingId,
    Guid GuestId,
    Guid RoomId,
    decimal TotalAmount) : IDomainEvent, INotification;

public sealed record BookingConfirmedDomainEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    Guid BookingId,
    Guid GuestId) : IDomainEvent, INotification;

public sealed record BookingCancelledDomainEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    Guid BookingId,
    Guid GuestId) : IDomainEvent, INotification;

// ─────────────────── REVIEW EVENTS ───────────────────

public sealed record ReviewCreatedDomainEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    Guid ReviewId,
    Guid PropertyId,
    Guid GuestId,
    int Rating) : IDomainEvent, INotification;

// ─────────────────── PAYMENT EVENTS ───────────────────

public sealed record PaymentSucceededDomainEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    Guid PaymentId,
    Guid BookingId,
    decimal Amount) : IDomainEvent, INotification;
