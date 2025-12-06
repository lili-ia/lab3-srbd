using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab3.Models;

public class Subscription
{
    [Key] 
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int SubscriptionId { get; set; }
    
    public int UserId { get; set; }

    public string ServiceName { get; set; }
    
    public decimal Cost { get; set; }
    
    public string Currency { get; set; } = "UAH";
    
    public string BillingCycle { get; set; }
    
    public DateTime StartDate { get; set; }
    
    public DateTime NextRenewalDate { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public string Notes { get; set; }

    public User User { get; set; }
    
    public List<Reminder>? Reminders { get; set; }
}