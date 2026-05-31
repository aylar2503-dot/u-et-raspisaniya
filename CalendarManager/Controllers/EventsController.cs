using System.Security.Claims;
using CalendarManager.DTOs;
using CalendarManager.Enums;
using CalendarManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace CalendarManager.Controllers;
[ApiController]
[Route("api/events")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;
    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }
    [HttpGet]
    public async Task<ActionResult<List<EventDto>>> GetEvents(
        [FromQuery] EventType? type,
        [FromQuery] EventStatus? status,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var userId = GetUserId();
        var events = await _eventService.GetEventsAsync(userId, type, status, from, to);
        return Ok(events);
    }
    [HttpGet("search")]
    public async Task<ActionResult<List<EventDto>>> Search([FromQuery] string query)
    {
        var userId = GetUserId();
        var events = await _eventService.SearchAsync(userId, query);
        return Ok(events);
    }
    [HttpGet("date")]
    public async Task<ActionResult<List<EventDto>>> GetByDate([FromQuery] DateTime date)
    {
        var userId = GetUserId();
        var events = await _eventService.GetByDateAsync(userId, date);
        return Ok(events);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        try
        {
            var userId = GetUserId();
            var result = await _eventService.GetByIdAsync(id, userId);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(CreateEventDto dto)
    {
        try
        {
            var userId = GetUserId();
            var result = await _eventService.CreateAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventDto>> Update(int id, UpdateEventDto dto)
    {
        try
        {
            var userId = GetUserId();
            var result = await _eventService.UpdateAsync(id, dto, userId);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var userId = GetUserId();
            await _eventService.DeleteAsync(id, userId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(value, out var userId))
            throw new UnauthorizedAccessException("Пользователь не авторизован.");
        return userId;
    }
}
