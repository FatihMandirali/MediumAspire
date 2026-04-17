using Customer.Application.Abstractions.Messaging;

namespace Customer.Application.Features.Customers.GetOrderById;


public sealed record GetOrderByIdQuery: IQuery<OrderResponse>;