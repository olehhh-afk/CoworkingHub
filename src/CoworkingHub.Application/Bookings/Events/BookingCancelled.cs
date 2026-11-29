namespace CoworkingHub.Application.Bookings.Events;

public sealed record BookingCancelled(
    Guid BookingId,
    Guid RoomId,
    Guid UserId,
    DateTime CancelledAtUtc);
