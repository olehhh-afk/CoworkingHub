using CoworkingHub.Domain.Entities;

namespace CoworkingHub.Domain.Interfaces;

public interface IBookingWriteRepository
{
    Task AddAsync(Booking booking, CancellationToken ct = default);
    Task UpdateAsync(Booking booking, CancellationToken ct = default);
}
