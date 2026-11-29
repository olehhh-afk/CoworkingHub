using CoworkingHub.Application.Analytics;
using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Events;
using CoworkingHub.Application.Interfaces;
using CoworkingHub.Application.Notifications;
using CoworkingHub.Application.Pricing;
using CoworkingHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CoworkingHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Transient: легковагові stateless-компоненти
        services.AddTransient<IBookingPriceCalculator, StandardBookingPriceCalculator>();

        // Scoped: сервіси прикладного рівня на час виконання HTTP-запиту
        services.AddScoped<IBookingAvailabilityValidator, BookingAvailabilityValidator>();
        services.AddScoped<IBookingService, BookingService>();

        // Event-Driven Design: шина подій та обробники
        services.AddScoped<IEventBus, InProcessEventBus>();
        services.AddScoped<IEventHandler<BookingCreated>, BookingCreatedNotificationHandler>();
        services.AddScoped<IEventHandler<BookingCreated>, BookingAnalyticsHandler>();
        services.AddScoped<IEventHandler<BookingCancelled>, BookingCancelledNotificationHandler>();
        services.AddScoped<IEventHandler<BookingCancelled>, BookingAnalyticsHandler>();

        return services;
    }
}
