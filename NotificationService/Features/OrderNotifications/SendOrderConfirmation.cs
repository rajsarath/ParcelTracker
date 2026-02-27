using MediatR;

namespace NotificationService.Features.OrderNotifications
{
    public class SendOrderConfirmation
    {

        public class SendOrderConfirmationEmailHandler : INotificationHandler<OrderCreatedIntegrationEvent>
        {
            private readonly ILogger<SendOrderConfirmationEmailHandler> _logger;

            public SendOrderConfirmationEmailHandler(ILogger<SendOrderConfirmationEmailHandler> logger)
            {
                _logger = logger;
            }

            public async Task Handle(OrderCreatedIntegrationEvent notification, CancellationToken cancellationToken)
            {
                _logger.LogInformation(
                    "--- SIMULATING EMAIL SEND --- \n" +
                    $"To: Customer {notification.CustomerId} \n" +
                    $"Subject: Order Confirmation #{notification.OrderId} \n" +
                    $"Body: Your order total is {notification.TotalAmount:C}. Thank you!");

                await Task.Delay(500, cancellationToken);
            }
        }
    }
}
