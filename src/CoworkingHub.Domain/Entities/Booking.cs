using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Domain.Entities;

public enum BookingStatus
{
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

    public Booking(Guid roomId, Guid userId, TimeSlot slot, decimal totalPrice)
    {
        if (roomId == Guid.Empty) throw new ArgumentException("Некоректний ідентифікатор кімнати.");
        if (userId == Guid.Empty) throw new ArgumentException("Некоректний ідентифікатор користувача.");
        if (totalPrice < 0) throw new ArgumentException("Вартість не може бути від'ємною.");

        Id = Guid.NewGuid();
        RoomId = roomId;
        UserId = userId;
        Slot = slot;
        TotalPrice = totalPrice;
        Status = BookingStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Бронювання вже скасовано.");

        Status = BookingStatus.Cancelled;
    }
}
