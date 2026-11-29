using CoworkingHub.Domain.ValueObjects;

namespace CoworkingHub.Application.Interfaces;

public interface IBookingPriceCalculator
{
    decimal CalculatePrice(TimeSlot slot, decimal hourlyRate);
}
