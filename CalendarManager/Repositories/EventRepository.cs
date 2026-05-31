using CalendarManager.Data;
using CalendarManager.Enums;
using CalendarManager.Models;
using Microsoft.EntityFrameworkCore;
namespace CalendarManager.Repositories;
public class EventRepository : IEventRepository
{
    private readonly AppDbContext _context;
    public EventRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<CalendarEvent>> GetUserEventsAsync(
        int userId,
        EventType? type,
        EventStatus? status,
        DateTime? from,
        DateTime? to)
    {
        var query = _context.CalendarEvents
            .Include(e => e.Participants)
            .Where(e => e.UserId == userId)
            .AsQueryable();
        if (type.HasValue)
            query = query.Where(e => e.Type == type.Value);
        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);
        if (from.HasValue)
        {
            var fromUtc = DateTime.SpecifyKind(from.Value, DateTimeKind.Utc);
            query = query.Where(e => e.StartDateTime >= fromUtc);
        }
        if (to.HasValue)
        {
            var toUtc = DateTime.SpecifyKind(to.Value, DateTimeKind.Utc);
            query = query.Where(e => e.StartDateTime <= toUtc);
        }
        return await query
            .OrderBy(e => e.StartDateTime)
            .ToListAsync();
    }
    public async Task<List<CalendarEvent>> SearchAsync(int userId, string queryText)
    {
        var lowered = queryText.ToLower();
        return await _context.CalendarEvents
            .Include(e => e.Participants)
            .Where(e => e.UserId == userId &&
                        (e.Title.ToLower().Contains(lowered) ||
                         (e.Description != null && e.Description.ToLower().Contains(lowered))))
            .OrderBy(e => e.StartDateTime)
            .ToListAsync();
    }
    public async Task<List<CalendarEvent>> GetByDateAsync(int userId, DateTime date)
    {
        var startOfDay = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var endOfDay = startOfDay.AddDays(1);
        return await _context.CalendarEvents
            .Include(e => e.Participants)
            .Where(e => e.UserId == userId &&
                        e.StartDateTime >= startOfDay &&
                        e.StartDateTime < endOfDay)
            .OrderBy(e => e.StartDateTime)
            .ToListAsync();
    }
    public Task<CalendarEvent?> GetByIdAsync(int id, int userId)
    {
        return _context.CalendarEvents
            .Include(e => e.Participants)
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
    }
    public async Task AddAsync(CalendarEvent calendarEvent)
    {
        _context.CalendarEvents.Add(calendarEvent);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateAsync(CalendarEvent calendarEvent)
    {
        _context.CalendarEvents.Update(calendarEvent);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(CalendarEvent calendarEvent)
    {
        _context.CalendarEvents.Remove(calendarEvent);
        await _context.SaveChangesAsync();
    }
    public Task<bool> HasOverlapAsync(
        int userId,
        DateTime start,
        DateTime end,
        int? excludeEventId = null)
    {
        return _context.CalendarEvents.AnyAsync(e =>
            e.UserId == userId &&
            (!excludeEventId.HasValue || e.Id != excludeEventId.Value) &&
            start < e.EndDateTime &&
            end > e.StartDateTime);
    }
}
