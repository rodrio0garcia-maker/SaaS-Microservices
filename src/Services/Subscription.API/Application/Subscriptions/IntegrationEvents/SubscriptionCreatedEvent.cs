namespace Subscription.API.Application.IntegrationEvents;

// Los eventos suelen ser records porque son inmutables
public record SubscriptionCreatedEvent(Guid SubscriptionId, Guid UserId, string PlanName);