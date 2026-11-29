using CoworkingHub.Application.Interfaces;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace CoworkingHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Singleton: спільний стан In-Memory сховища та системний годинник на весь час роботи застосунку
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<InMemoryBookingRepository>();
        services.AddSingleton<IBookingReadRepository>(sp => sp.GetRequiredService<InMemoryBookingRepository>());
        services.AddSingleton<IBookingWriteRepository>(sp => sp.GetRequiredService<InMemoryBookingRepository>());

        // Scoped: шлюзи до зовнішніх каталогів на межі запиту
        services.AddScoped<IRoomCatalogGateway, StubRoomCatalogGateway>();

        return services;
    }
}
