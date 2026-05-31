using CalendarManager.Enums;
namespace CalendarManager.DTOs;
public class EventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string? Location { get; set; }
    public EventType Type { get; set; }
    public EventStatus Status { get; set; }
    public bool ReminderEnabled { get; set; }
    public int? ReminderMinutesBefore { get; set; }
    public DateTime? ReminderDateTime { get; set; }
    public RecurrenceType RecurrenceType { get; set; }
    public DateTime? RecurrenceEndDate { get; set; }
    public List<ParticipantDto> Participants { get; set; } = new();
}
