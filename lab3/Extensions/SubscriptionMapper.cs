using lab3.Dtos;
using lab3.Models;

namespace lab3.Extensions;

public static class SubscriptionMapper
{
    public static SubscriptionDto ToDto(this Subscription subscription) => new()
    {
        SubscriptionId = subscription.SubscriptionId,
        UserId = subscription.UserId,
        ServiceName = subscription.ServiceName,
        Cost = subscription.Cost,
        Currency = subscription.Currency,
        BillingCycle = subscription.BillingCycle,
        StartDate = subscription.StartDate,
        NextRenewalDate = subscription.NextRenewalDate,
        IsActive = subscription.IsActive,
        Notes = subscription.Notes,
        Reminders = subscription.Reminders?
            .Select(r => r.ToDto())
            .ToList()
    };
}