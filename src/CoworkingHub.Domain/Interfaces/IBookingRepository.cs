using CoworkingHub.Domain.Entities;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Domain.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken ct = default);
    Task<bool> HasOverlappingBookingAsync(Guid roomId, TimeSlot slot, CancellationToken ct = default);
    Task AddAsync(Booking booking, CancellationToken ct = default);
    Task UpdateAsync(Booking booking, CancellationToken ct = default);
}
