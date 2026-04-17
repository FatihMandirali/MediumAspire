using Customer.Application.Abstractions.Messaging;
using Customer.Application.Features.Customers.GetOrderById;
using SharedKernel;

namespace Customer.API.Endpoints.Customers;

public class GetOrderById: IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customer/order/{id}", async (
                int id,
                IQueryHandler<GetOrderByIdQuery, OrderResponse> handler,
                CancellationToken cancellationToken) =>
            {
                var query = new GetOrderByIdQuery();

                Result<OrderResponse> result = await handler.Handle(query, cancellationToken);

                return result;
            })
            .WithTags(Tags.Users);
    }
}