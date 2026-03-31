using Microsoft.EntityFrameworkCore;
using Subscription.API.Domain.Entities;
using MassTransit;

namespace Subscription.API.Infrastructure.Persistence;

public class SubscriptionDbContext : DbContext
{
    public SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options) : base(options) { }

    public DbSet<Subscription.API.Domain.Entities.Subscription> Subscriptions => Set<Subscription.API.Domain.Entities.Subscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Subscription.API.Domain.Entities.Subscription>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PlanName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        // Esto le dice a EF Core que cree las tablas para que los mensajes 
        // viajen de forma segura y atómica.
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}