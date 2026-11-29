namespace CoworkingHub.Application.Interfaces;

public sealed record RoomInfoDto(Guid RoomId, decimal HourlyRate, bool IsAvailable);

public interface IRoomCatalogGateway
{
    Task<RoomInfoDto?> GetRoomInfoAsync(Guid roomId, CancellationToken ct = default);
}
