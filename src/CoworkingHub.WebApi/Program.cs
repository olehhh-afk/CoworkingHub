using CoworkingHub.Application.Analytics;
using CoworkingHub.Application.Bookings.Events;
using CoworkingHub.Application.Events;
using CoworkingHub.Application.Interfaces;
using CoworkingHub.Application.Notifications;
using CoworkingHub.Application.Services;
using CoworkingHub.Domain.Interfaces;
using CoworkingHub.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Persistence & Gateways
builder.Services.AddScoped<IBookingRepository, InMemoryBookingRepository>();
builder.Services.AddScoped<IRoomCatalogGateway, StubRoomCatalogGateway>();

// Event-Driven Design: шина подій та незалежні споживачі (Consumers)
builder.Services.AddScoped<IEventBus, InProcessEventBus>();
builder.Services.AddScoped<IEventHandler<BookingCreated>, BookingCreatedNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookingCreated>, BookingAnalyticsHandler>();
builder.Services.AddScoped<IEventHandler<BookingCancelled>, BookingCancelledNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookingCancelled>, BookingAnalyticsHandler>();

// Application Services
builder.Services.AddScoped<BookingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
