namespace CoworkingHub.Application.Interfaces;

public interface IClock
{
    DateTime UtcNow { get; }
}
