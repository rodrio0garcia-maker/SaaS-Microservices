using MassTransit;
using Subscription.API.Application.IntegrationEvents;

namespace Notification.Service.Consumers;

public class SubscriptionCreatedConsumer : IConsumer<SubscriptionCreatedEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionCreatedEvent> context)
    {
        var msg = context.Message;
        Console.WriteLine("================================================");
        Console.WriteLine($"[EVENTO RECIBIDO] Procesando suscripción...");
        Console.WriteLine($"ID: {msg.SubscriptionId} | Plan: {msg.PlanName}");
        Console.WriteLine("================================================");
        await Task.CompletedTask;
    }
}