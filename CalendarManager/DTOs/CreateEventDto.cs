using System.ComponentModel.DataAnnotations;
using CalendarManager.Enums;
namespace CalendarManager.DTOs;
public class CreateEventDto
{
    [Required(ErrorMessage = "Введите название события.")]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required(ErrorMessage = "Укажите дату и время начала.")]
    public DateTime StartDateTime { get; set; }
    [Required(ErrorMessage = "Укажите дату и время окончания.")]
    public DateTime EndDateTime { get; set; }
    public string? Location { get; set; }
    public EventType Type { get; set; } = EventType.Meeting;
    public EventStatus Status { get; set; } = EventStatus.Planned;
    public bool ReminderEnabled { get; set; }
    public int? ReminderMinutesBefore { get; set; }
    public RecurrenceType RecurrenceType { get; set; } = RecurrenceType.None;
    public DateTime? RecurrenceEndDate { get; set; }
    public List<ParticipantDto> Participants { get; set; } = new();
}
