using SharedKernel.Events;

namespace OrderService.Domain.Events
{
    public record OrderCreatedEvent(Guid OrderId, Guid CustomerId, decimal TotalAmount) : DomainEvent
    {
        // The publisher explicitly declares its outgoing contract here
        public override string EventType => "order.created.v1";
    }
}
