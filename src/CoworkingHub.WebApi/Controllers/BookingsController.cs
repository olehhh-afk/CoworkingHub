using CoworkingHub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingHub.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService) => _bookingService = bookingService;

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
            var bookingId = await _bookingService.CreateBookingAsync(command, ct);
            return CreatedAtAction(nameof(GetAll), new { id = bookingId }, new { Id = bookingId });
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
