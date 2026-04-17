using Customer.Application.Abstractions.Messaging;
using Customer.Application.Abstractions.Services.Order;
using SharedKernel;

namespace Customer.Application.Features.Customers.GetOrderById;

public class GetOrderByIdQueryHandler(IOrderService orderService)  : IQueryHandler<GetOrderByIdQuery, OrderResponse>
{
    public async Task<Result<OrderResponse>> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
    {
        var result = await orderService.GetOrderNameByIdAsync(Guid.NewGuid());
        return new OrderResponse
        {
            Name = result
        };
    }
}