using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab3.Models;

public class Reminder
{
    [Key] 
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ReminderId { get; set; }
    
    public int SubscriptionId { get; set; }
    
    public int ReminderDaysBefore { get; set; }
    
    public bool IsEnabled { get; set; } = true;
    
    public DateTime? LastSentDate { get; set; }
    
    public DateTime CreatedAt { get; set; }

    public Subscription Subscription { get; set; }
}