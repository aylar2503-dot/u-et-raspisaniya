using CalendarManager.Enums;
using CalendarManager.Models;
namespace CalendarManager.Repositories;
public interface IEventRepository
{
    Task<List<CalendarEvent>> GetUserEventsAsync(
        int userId,
        EventType? type,
        EventStatus? status,
        DateTime? from,
        DateTime? to);
    Task<List<CalendarEvent>> SearchAsync(int userId, string query);
    Task<List<CalendarEvent>> GetByDateAsync(int userId, DateTime date);
    Task<CalendarEvent?> GetByIdAsync(int id, int userId);
    Task AddAsync(CalendarEvent calendarEvent);
    Task UpdateAsync(CalendarEvent calendarEvent);
    Task DeleteAsync(CalendarEvent calendarEvent);
    Task<bool> HasOverlapAsync(
        int userId,
        DateTime start,
        DateTime end,
        int? excludeEventId = null);
}
