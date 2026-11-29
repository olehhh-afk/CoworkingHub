using CoworkingHub.Application.Services;
using CoworkingHub.Domain.Entities;

namespace CoworkingHub.Application.Interfaces;

public interface IBookingService
{
    Task<Guid> CreateBookingAsync(CreateBookingCommand command, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetAllBookingsAsync(CancellationToken ct = default);
    Task CancelBookingAsync(Guid bookingId, CancellationToken ct = default);
}
