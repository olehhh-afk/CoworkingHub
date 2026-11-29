using CoworkingHub.Application.Interfaces;
using CoworkingHub.Domain.Entities;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Infrastructure.Persistence;

public class InMemoryBookingRepository : IBookingRepository
{
    private static readonly List<Booking> _bookings = new();

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_bookings.FirstOrDefault(b => b.Id == id));

    public Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Booking>>(_bookings.ToList());

    public Task<bool> HasOverlappingBookingAsync(Guid roomId, TimeSlot slot, CancellationToken ct = default)
    {
        bool overlaps = _bookings.Any(b =>
            b.RoomId == roomId &&
            b.Status != BookingStatus.Cancelled &&
            b.Slot.OverlapsWith(slot));

        return Task.FromResult(overlaps);
    }

    public Task AddAsync(Booking booking, CancellationToken ct = default)
    {
        _bookings.Add(booking);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Booking booking, CancellationToken ct = default) =>
        Task.CompletedTask;
}

public class StubRoomCatalogGateway : IRoomCatalogGateway
{
    public Task<RoomInfoDto?> GetRoomInfoAsync(Guid roomId, CancellationToken ct = default)
    {
        return Task.FromResult<RoomInfoDto?>(new RoomInfoDto(roomId, HourlyRate: 350m, IsAvailable: true));
    }
}
