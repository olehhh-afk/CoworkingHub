using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Domain.Entities;

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled
}

public class Booking
{
    public Guid Id { get; private set; }
    public Guid RoomId { get; private set; }
    public Guid UserId { get; private set; }
    public TimeSlot Slot { get; private set; }
    public decimal TotalPrice { get; private set; }
    public BookingStatus Status { get; private set; }

    private Booking() { }

    public Booking(Guid roomId, Guid userId, TimeSlot slot, decimal hourlyRate)
    {
        if (roomId == Guid.Empty) throw new ArgumentException("Некоректний ID кімнати.");
        if (userId == Guid.Empty) throw new ArgumentException("Некоректний ID користувача.");
        if (hourlyRate <= 0) throw new ArgumentException("Тариф має бути більшим за нуль.");

        Id = Guid.NewGuid();
        RoomId = roomId;
        UserId = userId;
        Slot = slot;
        TotalPrice = Math.Round((decimal)slot.DurationInHours * hourlyRate, 2);
        Status = BookingStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Бронювання вже скасовано.");

        if (Slot.Start <= DateTime.UtcNow.AddHours(1))
            throw new InvalidOperationException("Скасування можливе не пізніше ніж за 1 годину до початку.");

        Status = BookingStatus.Cancelled;
    }
}
