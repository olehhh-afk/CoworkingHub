using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Common;
using CoworkingHub.Application.Events;
using CoworkingHub.Application.Interfaces;
using CoworkingHub.Domain.Entities;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Application.Services;

public sealed record CreateBookingCommand(Guid RoomId, Guid UserId, DateTime Start, DateTime End);

public class BookingService : IBookingService
{
    private readonly IBookingReadRepository _bookingReadRepository;
    private readonly IBookingWriteRepository _bookingWriteRepository;
    private readonly IBookingAvailabilityValidator _availabilityValidator;
    private readonly IBookingPriceCalculator _priceCalculator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBus _eventBus;
    private readonly IClock _clock;

    public BookingService(
        IBookingReadRepository bookingReadRepository,
        IBookingWriteRepository bookingWriteRepository,
        IBookingAvailabilityValidator availabilityValidator,
        IBookingPriceCalculator priceCalculator,
        IUnitOfWork unitOfWork,
        IEventBus eventBus,
        IClock clock)
    {
        _bookingReadRepository = bookingReadRepository;
        _bookingWriteRepository = bookingWriteRepository;
        _availabilityValidator = availabilityValidator;
        _priceCalculator = priceCalculator;
        _unitOfWork = unitOfWork;
        _eventBus = eventBus;
        _clock = clock;
    }

    public async Task<Guid> CreateBookingAsync(CreateBookingCommand command, CancellationToken ct = default)
    {
        var slot = new TimeSlot(command.Start, command.End);

        var roomInfo = await _availabilityValidator.ValidateAndGetRoomAsync(command.RoomId, slot, ct);
        var totalPrice = _priceCalculator.CalculatePrice(slot, roomInfo.HourlyRate);

        var booking = new Booking(command.RoomId, command.UserId, slot, totalPrice);

        // Репозиторій готує зміну, а Unit of Work атомарно фіксує транзакцію
        await _bookingWriteRepository.AddAsync(booking, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        await _eventBus.PublishAsync(
            new BookingCreated(booking.Id, booking.RoomId, booking.UserId, slot.Start, slot.End, booking.TotalPrice),
            ct);

        return booking.Id;
    }

    public Task<IReadOnlyList<Booking>> GetAllBookingsAsync(CancellationToken ct = default) =>
        _bookingReadRepository.GetAllAsync(ct);

    public async Task CancelBookingAsync(Guid bookingId, CancellationToken ct = default)
    {
        var booking = await _bookingReadRepository.GetByIdAsync(bookingId, ct)
            ?? throw new InvalidOperationException("Бронювання не знайдено.");

        booking.Cancel();

        await _bookingWriteRepository.UpdateAsync(booking, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        await _eventBus.PublishAsync(
            new BookingCancelled(booking.Id, booking.RoomId, booking.UserId, _clock.UtcNow),
            ct);
    }
}
