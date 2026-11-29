using System.Text;
using CoworkingHub.Application.Analytics;
using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Events;
using CoworkingHub.Application.Interfaces;
using CoworkingHub.Application.Notifications;
using CoworkingHub.Application.Pricing;
using CoworkingHub.Application.Services;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Infrastructure.Persistence;

Console.OutputEncoding = Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DIP & ISP: Реєстрація розділених репозиторіїв читання та запису
builder.Services.AddSingleton<InMemoryBookingRepository>();
builder.Services.AddSingleton<IBookingReadRepository>(sp => sp.GetRequiredService<InMemoryBookingRepository>());
builder.Services.AddSingleton<IBookingWriteRepository>(sp => sp.GetRequiredService<InMemoryBookingRepository>());

// DIP: Реєстрація шлюзів, валідаторів та стратегії розрахунку вартості
builder.Services.AddScoped<IRoomCatalogGateway, StubRoomCatalogGateway>();
builder.Services.AddScoped<IBookingAvailabilityValidator, BookingAvailabilityValidator>();
builder.Services.AddScoped<IBookingPriceCalculator, StandardBookingPriceCalculator>();
builder.Services.AddScoped<BookingService>();

// Event-Driven Design: Шина подій та обробники
builder.Services.AddScoped<IEventBus, InProcessEventBus>();
builder.Services.AddScoped<IEventHandler<BookingCreated>, BookingCreatedNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookingCreated>, BookingAnalyticsHandler>();
builder.Services.AddScoped<IEventHandler<BookingCancelled>, BookingCancelledNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookingCancelled>, BookingAnalyticsHandler>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
