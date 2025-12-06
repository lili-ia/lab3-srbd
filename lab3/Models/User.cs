using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab3.Models;

public class User
{
    [Key] 
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UserId { get; set; }
    
    public string Auth0Id { get; set; }
    
    public string Username { get; set; }
    
    public string Email { get; set; }
    
    public DateTime CreatedAt { get; set; }

    public ICollection<Subscription> Subscriptions { get; set; }
}