namespace CoworkingHub.Application.Events;

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent evt, CancellationToken ct = default);
}
