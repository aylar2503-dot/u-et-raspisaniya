using CalendarManager.Services;
namespace CalendarManager.Tests;
public class EventServiceUnitTests
{
    [Fact]
    public void CalculateReminder_ShouldReturnCorrectReminderDateTime()
    {
        // Arrange
        var startDateTime = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        // Act
        var result = EventService.CalculateReminder(startDateTime, true, 30);
        // Assert
        Assert.Equal(new DateTime(2026, 6, 1, 9, 30, 0, DateTimeKind.Utc), result);
    }
    [Fact]
    public void CalculateReminder_ShouldReturnNull_WhenReminderDisabled()
    {
        // Arrange
        var startDateTime = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        // Act
        var result = EventService.CalculateReminder(startDateTime, false, 30);
        // Assert
        Assert.Null(result);
    }
    [Fact]
    public void CalculateReminder_ShouldThrowException_WhenMinutesBeforeIsNegative()
    {
        // Arrange
        var startDateTime = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            EventService.CalculateReminder(startDateTime, true, -10));
    }
    [Fact]
    public void ValidateEventTime_ShouldNotThrow_WhenEndDateTimeIsLaterThanStartDateTime()
    {
        // Arrange
        var startDateTime = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        var endDateTime = new DateTime(2026, 6, 1, 11, 0, 0, DateTimeKind.Utc);
        // Act
        var exception = Record.Exception(() =>
            EventService.ValidateEventTime(startDateTime, endDateTime));
        // Assert
        Assert.Null(exception);
    }
    [Fact]
    public void ValidateEventTime_ShouldThrowException_WhenEndDateTimeIsEarlierThanStartDateTime()
    {
        // Arrange
        var startDateTime = new DateTime(2026, 6, 1, 11, 0, 0, DateTimeKind.Utc);
        var endDateTime = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            EventService.ValidateEventTime(startDateTime, endDateTime));
    }
    [Fact]
    public void ValidateEventTime_ShouldThrowException_WhenEndDateTimeEqualsStartDateTime()
    {
        // Arrange
        var startDateTime = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        var endDateTime = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            EventService.ValidateEventTime(startDateTime, endDateTime));
    }
}
