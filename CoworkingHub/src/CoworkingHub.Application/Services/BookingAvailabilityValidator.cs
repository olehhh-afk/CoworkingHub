using CoworkingHub.Application.Interfaces;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Application.Services;

public sealed class BookingAvailabilityValidator : IBookingAvailabilityValidator
{
    private readonly IRoomCatalogGateway _roomCatalogGateway;
    private readonly IBookingReadRepository _bookingReadRepository;

    public BookingAvailabilityValidator(
        IRoomCatalogGateway roomCatalogGateway,
        IBookingReadRepository bookingReadRepository)
    {
        _roomCatalogGateway = roomCatalogGateway;
        _bookingReadRepository = bookingReadRepository;
    }

    public async Task<RoomInfoDto> ValidateAndGetRoomAsync(Guid roomId, TimeSlot slot, CancellationToken ct = default)
    {
        var roomInfo = await _roomCatalogGateway.GetRoomInfoAsync(roomId, ct)
            ?? throw new InvalidOperationException("Кімнату не знайдено.");

        if (!roomInfo.IsAvailable)
            throw new InvalidOperationException("Кімната недоступна для бронювання.");

        bool isOccupied = await _bookingReadRepository.HasOverlappingBookingAsync(roomId, slot, ct);
        if (isOccupied)
            throw new InvalidOperationException("На обраний час кімната вже зайнята.");

        return roomInfo;
    }
}
