namespace Subscription.API.Application.IntegrationEvents;

public record SubscriptionCreatedEvent(Guid SubscriptionId, Guid UserId, string PlanName);