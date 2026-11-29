namespace CoworkingHub.Domain.ValueObjects;

public sealed record TimeSlot
{
    public DateTime Start { get; }
    public DateTime End { get; }

    public TimeSlot(DateTime start, DateTime end)
    {
        if (start >= end)
            throw new ArgumentException("Час початку має бути раніше за час завершення.");

        if (start < DateTime.UtcNow)
            throw new ArgumentException("Неможливо створити бронювання в минулому.");

        Start = start;
        End = end;
    }

    public double DurationInHours => (End - Start).TotalHours;

    public bool OverlapsWith(TimeSlot other) =>
        Start < other.End && End > other.Start;
}
