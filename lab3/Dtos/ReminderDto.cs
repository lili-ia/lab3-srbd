namespace lab3.Dtos;

public class ReminderDto
{
    public int ReminderId { get; set; }
    
    public int SubscriptionId { get; set; }
    
    public int ReminderDaysBefore { get; set; }
    
    public bool IsEnabled { get; set; } = true;
    
    public DateTime? LastSentDate { get; set; }
    
    public DateTime CreatedAt { get; set; }
}