using MediatR;

namespace Subscription.API.Application.Subscriptions.Commands;

// El "Contrato" de lo que el cliente nos envía
public record CreateSubscriptionCommand(Guid UserId, string PlanName) : IRequest<Guid>;