using MediatR;
using MassTransit;
using Subscription.API.Infrastructure.Persistence;
using Subscription.API.Application.IntegrationEvents;
using Subscription.API.Application.Subscriptions.Commands;

public class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, Guid>
{
    private readonly SubscriptionDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint; // <--- Nuevo: El "emisor" de mensajes

    public CreateSubscriptionCommandHandler(SubscriptionDbContext context, IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = new Subscription.API.Domain.Entities.Subscription
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            PlanName = request.PlanName,
            IsActive = true
        };

        // 1. Agregamos a la memoria del contexto
        _context.Subscriptions.Add(subscription);

        // 2. PUBLICAMOS ANTES DEL SAVE (MassTransit detecta el contexto y lo guarda en el Outbox)
        await _publishEndpoint.Publish(new SubscriptionCreatedEvent(
            subscription.Id, 
            subscription.UserId, 
            subscription.PlanName
        ), cancellationToken);

        // 3. GUARDAMOS TODO JUNTO (Aquí se hace el INSERT en Subscriptions y en OutboxMessage)
        await _context.SaveChangesAsync(cancellationToken);

        return subscription.Id;
    }
}