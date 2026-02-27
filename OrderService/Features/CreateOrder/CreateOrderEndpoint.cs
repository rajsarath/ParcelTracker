using Carter;
using MediatR;

namespace OrderService.Features.CreateOrder
{
    public class CreateOrderEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/orders", async (CreateOrderCommand command, IMediator mediator) =>
            {
                var orderId = await mediator.Send(command);

                // Return 201 Created with the new ID
                return Results.Created($"/api/orders/{orderId}", new { OrderId = orderId });
            })
            .WithName("CreateOrder")
            .WithTags("Orders");
        }
    }
}
