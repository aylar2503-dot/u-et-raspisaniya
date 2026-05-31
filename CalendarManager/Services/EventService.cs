using CalendarManager.DTOs;
using CalendarManager.Enums;
using CalendarManager.Models;
using CalendarManager.Repositories;
namespace CalendarManager.Services;
public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    public EventService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }
    public async Task<List<EventDto>> GetEventsAsync(
        int userId,
        EventType? type,
        EventStatus? status,
        DateTime? from,
        DateTime? to)
    {
        var events = await _eventRepository.GetUserEventsAsync(userId, type, status, from, to);
        return events.Select(MapToDto).ToList();
    }
    public async Task<List<EventDto>> SearchAsync(int userId, string query)
    {
        var events = await _eventRepository.SearchAsync(userId, query);
        return events.Select(MapToDto).ToList();
    }
    public async Task<List<EventDto>> GetByDateAsync(int userId, DateTime date)
    {
        var events = await _eventRepository.GetByDateAsync(userId, date);
        return events.Select(MapToDto).ToList();
    }
    public async Task<EventDto> GetByIdAsync(int id, int userId)
    {
        var calendarEvent = await _eventRepository.GetByIdAsync(id, userId);
        if (calendarEvent == null)
            throw new KeyNotFoundException("Событие не найдено.");
        return MapToDto(calendarEvent);
    }
    public async Task<EventDto> CreateAsync(CreateEventDto dto, int userId)
    {
        ValidateEventTime(dto.StartDateTime, dto.EndDateTime);
        var startUtc = DateTime.SpecifyKind(dto.StartDateTime, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(dto.EndDateTime, DateTimeKind.Utc);
        if (await _eventRepository.HasOverlapAsync(userId, startUtc, endUtc))
            throw new InvalidOperationException("Время события пересекается с другим событием.");
        var calendarEvent = new CalendarEvent
        {
            Title = dto.Title,
            Description = dto.Description,
            StartDateTime = startUtc,
            EndDateTime = endUtc,
            Location = dto.Location,
            Type = dto.Type,
            Status = dto.Status,
            ReminderEnabled = dto.ReminderEnabled,
            ReminderMinutesBefore = dto.ReminderMinutesBefore,
            ReminderDateTime = CalculateReminder(startUtc, dto.ReminderEnabled, dto.ReminderMinutesBefore),
            RecurrenceType = dto.RecurrenceType,
            RecurrenceEndDate = dto.RecurrenceEndDate.HasValue
                ? DateTime.SpecifyKind(dto.RecurrenceEndDate.Value, DateTimeKind.Utc)
                : null,
            UserId = userId,
            Participants = dto.Participants.Select(p => new EventParticipant
            {
                Name = p.Name,
                Email = p.Email
            }).ToList()
        };
        await _eventRepository.AddAsync(calendarEvent);
        return MapToDto(calendarEvent);
    }
    public async Task<EventDto> UpdateAsync(int id, UpdateEventDto dto, int userId)
    {
        ValidateEventTime(dto.StartDateTime, dto.EndDateTime);
        var calendarEvent = await _eventRepository.GetByIdAsync(id, userId);
        if (calendarEvent == null)
            throw new KeyNotFoundException("Событие не найдено.");
        var startUtc = DateTime.SpecifyKind(dto.StartDateTime, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(dto.EndDateTime, DateTimeKind.Utc);
        if (await _eventRepository.HasOverlapAsync(userId, startUtc, endUtc, id))
            throw new InvalidOperationException("Время события пересекается с другим событием.");
        calendarEvent.Title = dto.Title;
        calendarEvent.Description = dto.Description;
        calendarEvent.StartDateTime = startUtc;
        calendarEvent.EndDateTime = endUtc;
        calendarEvent.Location = dto.Location;
        calendarEvent.Type = dto.Type;
        calendarEvent.Status = dto.Status;
        calendarEvent.ReminderEnabled = dto.ReminderEnabled;
        calendarEvent.ReminderMinutesBefore = dto.ReminderMinutesBefore;
        calendarEvent.ReminderDateTime = CalculateReminder(startUtc, dto.ReminderEnabled, dto.ReminderMinutesBefore);
        calendarEvent.RecurrenceType = dto.RecurrenceType;
        calendarEvent.RecurrenceEndDate = dto.RecurrenceEndDate.HasValue
            ? DateTime.SpecifyKind(dto.RecurrenceEndDate.Value, DateTimeKind.Utc)
            : null;
        calendarEvent.Participants.Clear();
        foreach (var participant in dto.Participants)
        {
            calendarEvent.Participants.Add(new EventParticipant
            {
                Name = participant.Name,
                Email = participant.Email,
                EventId = calendarEvent.Id
            });
        }
        await _eventRepository.UpdateAsync(calendarEvent);
        return MapToDto(calendarEvent);
    }
    public async Task DeleteAsync(int id, int userId)
    {
        var calendarEvent = await _eventRepository.GetByIdAsync(id, userId);
        if (calendarEvent == null)
            throw new KeyNotFoundException("Событие не найдено.");
        await _eventRepository.DeleteAsync(calendarEvent);
    }
    public static void ValidateEventTime(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new InvalidOperationException("Дата окончания события должна быть позже даты начала.");
    }
    public static DateTime? CalculateReminder(DateTime start, bool enabled, int? minutesBefore)
    {
        if (!enabled || !minutesBefore.HasValue)
            return null;
        if (minutesBefore.Value < 0)
            throw new InvalidOperationException("Время напоминания не может быть отрицательным.");
        return start.AddMinutes(-minutesBefore.Value);
    }
    private static EventDto MapToDto(CalendarEvent calendarEvent)
    {
        return new EventDto
        {
            Id = calendarEvent.Id,
            Title = calendarEvent.Title,
            Description = calendarEvent.Description,
            StartDateTime = calendarEvent.StartDateTime,
            EndDateTime = calendarEvent.EndDateTime,
            Location = calendarEvent.Location,
            Type = calendarEvent.Type,
            Status = calendarEvent.Status,
            ReminderEnabled = calendarEvent.ReminderEnabled,
            ReminderMinutesBefore = calendarEvent.ReminderMinutesBefore,
            ReminderDateTime = calendarEvent.ReminderDateTime,
            RecurrenceType = calendarEvent.RecurrenceType,
            RecurrenceEndDate = calendarEvent.RecurrenceEndDate,
            Participants = calendarEvent.Participants.Select(p => new ParticipantDto
            {
                Name = p.Name,
                Email = p.Email
            }).ToList()
        };
    }
}
