using CalendarManager.DTOs;
using CalendarManager.Enums;
namespace CalendarManager.Services;
public interface IEventService
{
    Task<List<EventDto>> GetEventsAsync(
        int userId,
        EventType? type,
        EventStatus? status,
        DateTime? from,
        DateTime? to);
    Task<List<EventDto>> SearchAsync(int userId, string query);
    Task<List<EventDto>> GetByDateAsync(int userId, DateTime date);
    Task<EventDto> GetByIdAsync(int id, int userId);
    Task<EventDto> CreateAsync(CreateEventDto dto, int userId);
    Task<EventDto> UpdateAsync(int id, UpdateEventDto dto, int userId);
    Task DeleteAsync(int id, int userId);
}
