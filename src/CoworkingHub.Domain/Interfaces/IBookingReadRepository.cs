using CoworkingHub.Domain.Entities;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Domain.Interfaces;

public interface IBookingReadRepository
{
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken ct = default);
    Task<bool> HasOverlappingBookingAsync(Guid roomId, TimeSlot slot, CancellationToken ct = default);
}
