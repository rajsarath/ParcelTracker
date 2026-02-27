using static NotificationService.Shared.IIntegrationEvent;

namespace NotificationService.Features.OrderNotifications
{
    // 1. Tag it with the exact string coming from Kafka
    [EventSubscription("OrderCreatedEvent")]
    // We append "IntegrationEvent" to distinguish it from internal domain events,
    // but the name of the class doesn't matter to Kafka, only the JSON structure.
    public record OrderCreatedIntegrationEvent(
        Guid OrderId,
        Guid CustomerId,
        decimal TotalAmount
    // If OrderService sends more fields, we can safely omit them here if we don't need them!
    ) : IIntegrationEvent;
}
