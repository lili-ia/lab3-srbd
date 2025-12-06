namespace lab3.Dtos;

public class SubscriptionDto
{
    public int SubscriptionId { get; set; }
    
    public int UserId { get; set; }
    
    public string ServiceName { get; set; }
    
    public decimal Cost { get; set; }
    
    public string Currency { get; set; }
    
    public string BillingCycle { get; set; }
    
    public DateTime StartDate { get; set; }
    
    public DateTime NextRenewalDate { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public string Notes { get; set; }
    
    public List<ReminderDto>? Reminders { get; set; }
}