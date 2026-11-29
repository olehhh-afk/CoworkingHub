using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Events;
using Microsoft.Extensions.Logging;

namespace CoworkingHub.Application.Analytics;

public sealed class BookingAnalyticsHandler : IEventHandler<BookingCreated>, IEventHandler<BookingCancelled>
{
    private readonly ILogger<BookingAnalyticsHandler> _logger;

    public BookingAnalyticsHandler(ILogger<BookingAnalyticsHandler> logger)
        => _logger = logger;

    public Task HandleAsync(BookingCreated evt, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "[Analytics] Зафіксовано нове бронювання кімнати {RoomId}. Очікуваний дохід: +{TotalPrice} грн.",
            evt.RoomId, evt.TotalPrice);

        return Task.CompletedTask;
    }

    public Task HandleAsync(BookingCancelled evt, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "[Analytics] Зафіксовано скасування бронювання {BookingId} о {CancelledAtUtc:u}.",
            evt.BookingId, evt.CancelledAtUtc);

        return Task.CompletedTask;
    }
}
