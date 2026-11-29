using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Events;
using Microsoft.Extensions.Logging;

namespace CoworkingHub.Application.Notifications;

public sealed class BookingCancelledNotificationHandler : IEventHandler<BookingCancelled>
{
    private readonly ILogger<BookingCancelledNotificationHandler> _logger;

    public BookingCancelledNotificationHandler(ILogger<BookingCancelledNotificationHandler> logger)
        => _logger = logger;

    public Task HandleAsync(BookingCancelled evt, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "[Notification] Користувачу {UserId} надіслано повідомлення про скасування бронювання {BookingId}.",
            evt.UserId, evt.BookingId);

        return Task.CompletedTask;
    }
}
