namespace CoworkingHub.Application.Bookings.Events;

public sealed record BookingCreated(
    Guid BookingId,
    Guid RoomId,
    Guid UserId,
    DateTime Start,
    DateTime End,
    decimal TotalPrice);
