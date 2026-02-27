using MediatR;
using OrderService.Domain.Entities;
using OrderService.Domain.Events;
using OrderService.Domain.Interfaces;
using SharedKernel.Interfaces;

namespace OrderService.Features.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEventBus _eventBus;

        // Injecting our clean architecture abstractions
        public CreateOrderCommandHandler(IOrderRepository orderRepository, IEventBus eventBus)
        {
            _orderRepository = orderRepository;
            _eventBus = eventBus;
        }

        public async Task<Guid> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            // A. Create the Domain Entity (generates the Guid internally)
            var newOrder = new Order(command.CustomerId, command.Amount);

            // B. Persist to MongoDB
            await _orderRepository.AddAsync(newOrder);

            // C. Create the Event (This object contains the "order.created.v1" contract)
            var orderCreatedEvent = new OrderCreatedEvent(newOrder.Id, newOrder.CustomerId, newOrder.TotalAmount);

            // D. Publish to Kafka via the abstract EventBus
            await _eventBus.PublishAsync(orderCreatedEvent, cancellationToken);

            // E. Return the new Order ID back to the caller
            return newOrder.Id;
        }
    }
}
