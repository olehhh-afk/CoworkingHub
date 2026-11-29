using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Events;
using CoworkingHub.Application.Interfaces;
using CoworkingHub.Domain.Entities;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Application.Services;

public sealed record CreateBookingCommand(Guid RoomId, Guid UserId, DateTime Start, DateTime End);

public class BookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomCatalogGateway _roomCatalogGateway;
    private readonly IEventBus _eventBus;

    public BookingService(
        IBookingRepository bookingRepository,
        IRoomCatalogGateway roomCatalogGateway,
        IEventBus eventBus)
    {
        _bookingRepository = bookingRepository;
        _roomCatalogGateway = roomCatalogGateway;
        _eventBus = eventBus;
    }

    public async Task<Guid> CreateBookingAsync(CreateBookingCommand command, CancellationToken ct = default)
    {
        var roomInfo = await _roomCatalogGateway.GetRoomInfoAsync(command.RoomId, ct)
            ?? throw new InvalidOperationException("Кімнату не знайдено.");

        if (!roomInfo.IsAvailable)
            throw new InvalidOperationException("Кімната недоступна для бронювання.");

        var slot = new TimeSlot(command.Start, command.End);

        bool isOccupied = await _bookingRepository.HasOverlappingBookingAsync(command.RoomId, slot, ct);
        if (isOccupied)
            throw new InvalidOperationException("На обраний час кімната вже зайнята.");

        var booking = new Booking(command.RoomId, command.UserId, slot, roomInfo.HourlyRate);
        await _bookingRepository.AddAsync(booking, ct);

        // Публікація події без знання, які компоненти її обробляють (слабка зв'язаність)
        await _eventBus.PublishAsync(
            new BookingCreated(booking.Id, booking.RoomId, booking.UserId, slot.Start, slot.End, booking.TotalPrice),
            ct);

        return booking.Id;
    }

    public Task<IReadOnlyList<Booking>> GetAllBookingsAsync(CancellationToken ct = default) =>
        _bookingRepository.GetAllAsync(ct);

    public async Task CancelBookingAsync(Guid bookingId, CancellationToken ct = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId, ct)
            ?? throw new InvalidOperationException("Бронювання не знайдено.");

        booking.Cancel();
        await _bookingRepository.UpdateAsync(booking, ct);

        await _eventBus.PublishAsync(
            new BookingCancelled(booking.Id, booking.RoomId, booking.UserId, DateTime.UtcNow),
            ct);
    }
}
