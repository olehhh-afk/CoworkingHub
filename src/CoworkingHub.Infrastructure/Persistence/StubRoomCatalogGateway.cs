using CoworkingHub.Application.Interfaces;

namespace CoworkingHub.Infrastructure.Persistence;

public class StubRoomCatalogGateway : IRoomCatalogGateway
{
    public Task<RoomInfoDto?> GetRoomInfoAsync(Guid roomId, CancellationToken ct = default)
    {
        var room = new RoomInfoDto(roomId, "Conference Room Alpha", 350m, true);
        return Task.FromResult<RoomInfoDto?>(room);
    }
}
