using CoworkingHub.Application.Interfaces;

namespace CoworkingHub.Infrastructure.Persistence;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
