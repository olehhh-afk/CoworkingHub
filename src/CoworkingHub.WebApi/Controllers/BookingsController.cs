using CoworkingHub.Application.Interfaces;
using CoworkingHub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingHub.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    // Ін'єкція абстракції IBookingService замість конкретного класу BookingService
    public BookingsController(IBookingService bookingService) => _bookingService = bookingService;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var bookings = await _bookingService.GetAllBookingsAsync(ct);
        return Ok(bookings);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingCommand command, CancellationToken ct)
    {
        try
        {
            var id = await _bookingService.CreateBookingAsync(command, ct);
            return CreatedAtAction(nameof(GetAll), new { id }, new { id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        try
        {
            await _bookingService.CancelBookingAsync(id, ct);
            return NoContent();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
