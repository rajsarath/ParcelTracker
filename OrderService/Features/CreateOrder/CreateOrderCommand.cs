using System;
using MediatR;
using MongoDB.Driver;

namespace OrderService.Features.CreateOrder
{

    // Command to create a new order
    public record CreateOrderCommand(Guid OrderId, Guid CustomerId, decimal Amount) : IRequest<Guid>;

}
