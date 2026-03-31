using MediatR;
using Subscription.API.Domain.Entities;

namespace Subscription.API.Application.Subscriptions.Queries;

// No necesitamos enviarle datos, por eso el record está vacío. 
// Esperamos que nos devuelva una lista de suscripciones.
public record GetAllSubscriptionsQuery() : IRequest<List<Subscription.API.Domain.Entities.Subscription>>;