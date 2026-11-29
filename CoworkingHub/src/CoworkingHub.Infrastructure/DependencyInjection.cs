using CoworkingHub.Application.Common;
using CoworkingHub.Application.Interfaces;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace CoworkingHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Singleton: спільний контекст сховища та системний годинник
        services.AddSingleton<CoworkingDbContext>();
        services.AddSingleton<IClock, SystemClock>();

        // Scoped: репозиторії та Unit of Work на межі одного бізнес-запиту (як у методичці ПЗ №4–5)
        services.AddScoped<IBookingReadRepository, InMemoryBookingRepository>();
        services.AddScoped<IBookingWriteRepository, InMemoryBookingRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRoomCatalogGateway, StubRoomCatalogGateway>();

        return services;
    }
}
