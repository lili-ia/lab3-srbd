using lab3.Dtos;
using lab3.Models;

namespace lab3.Extensions;

public static class ReminderMapper
{
    public static ReminderDto ToDto(this Reminder reminder) => new()
    {
        ReminderId = reminder.ReminderId,
        SubscriptionId = reminder.SubscriptionId,
        ReminderDaysBefore = reminder.ReminderDaysBefore,
        IsEnabled = reminder.IsEnabled,
        LastSentDate = reminder.LastSentDate,
        CreatedAt = reminder.CreatedAt
    };
}