namespace CalendarManager.Models;
public class EventParticipant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int EventId { get; set; }
    public CalendarEvent? CalendarEvent { get; set; }
}
