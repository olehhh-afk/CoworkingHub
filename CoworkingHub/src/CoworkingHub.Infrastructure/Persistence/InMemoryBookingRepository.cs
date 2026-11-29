using CoworkingHub.Domain.Entities;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Infrastructure.Persistence;

public class InMemoryBookingRepository : IBookingReadRepository, IBookingWriteRepository
{
    private readonly CoworkingDbContext _dbContext;

    public InMemoryBookingRepository(CoworkingDbContext dbContext) => _dbContext = dbContext;

    public Task AddAsync(Booking booking, CancellationToken ct = default)
    {
        _dbContext.StageAdd(booking);
        return Task.CompletedTask;
    }

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_dbContext.Bookings.FirstOrDefault(b => b.Id == id));

    public Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Booking>>(_dbContext.Bookings.ToList());

    public Task<bool> HasOverlappingBookingAsync(Guid roomId, TimeSlot slot, CancellationToken ct = default)
    {
        bool overlaps = _dbContext.Bookings.Any(b =>
            b.RoomId == roomId &&
            b.Status == BookingStatus.Confirmed &&
            b.Slot.OverlapsWith(slot));

        return Task.FromResult(overlaps);
    }

    public Task UpdateAsync(Booking booking, CancellationToken ct = default)
    {
        _dbContext.StageUpdate(booking);
        return Task.CompletedTask;
    }
}
