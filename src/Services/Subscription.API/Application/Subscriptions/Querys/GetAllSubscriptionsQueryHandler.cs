using MediatR;
using Microsoft.EntityFrameworkCore;
using Subscription.API.Infrastructure.Persistence;

namespace Subscription.API.Application.Subscriptions.Queries;

public class GetAllSubscriptionsQueryHandler : IRequestHandler<GetAllSubscriptionsQuery, List<Domain.Entities.Subscription>>
{
    private readonly SubscriptionDbContext _context;

    public GetAllSubscriptionsQueryHandler(SubscriptionDbContext context)
    {
        _context = context;
    }

    public async Task<List<Domain.Entities.Subscription>> Handle(GetAllSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        // Traemos todo de la base de datos de forma asíncrona
        return await _context.Subscriptions.ToListAsync(cancellationToken);
    }
}