using CoworkingHub.Application.Interfaces;
using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Application.Pricing;

public sealed class StandardBookingPriceCalculator : IBookingPriceCalculator
{
    public decimal CalculatePrice(TimeSlot slot, decimal hourlyRate)
    {
        if (hourlyRate < 0)
            throw new ArgumentException("Погодинна ставка не може бути від'ємною.");

        var basePrice = (decimal)slot.DurationHours * hourlyRate;

        // Знижка 10% при бронюванні від 4 годин
        if (slot.DurationHours >= 4)
            return Math.Round(basePrice * 0.9m, 2);

        return Math.Round(basePrice, 2);
    }
}
