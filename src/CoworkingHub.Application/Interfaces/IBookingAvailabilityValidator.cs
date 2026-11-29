using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Application.Interfaces;

public interface IBookingAvailabilityValidator
{
    Task<RoomInfoDto> ValidateAndGetRoomAsync(Guid roomId, TimeSlot slot, CancellationToken ct = default);
}
