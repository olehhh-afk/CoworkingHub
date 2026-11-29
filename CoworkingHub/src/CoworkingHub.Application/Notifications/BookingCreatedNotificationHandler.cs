using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Events;
using Microsoft.Extensions.Logging;

namespace CoworkingHub.Application.Notifications;

public sealed class BookingCreatedNotificationHandler : IEventHandler<BookingCreated>
{
    private readonly ILogger<BookingCreatedNotificationHandler> _logger;

    public BookingCreatedNotificationHandler(ILogger<BookingCreatedNotificationHandler> logger)
        => _logger = logger;

    public Task HandleAsync(BookingCreated evt, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "[Notification] Користувачу {UserId} надіслано підтвердження бронювання {BookingId} (Кімната: {RoomId}, сума: {TotalPrice} грн).",
            evt.UserId, evt.BookingId, evt.RoomId, evt.TotalPrice);

        return Task.CompletedTask;
    }
}
