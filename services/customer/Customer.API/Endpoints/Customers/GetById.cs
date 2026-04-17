using Customer.Application.Abstractions.Messaging;
using Customer.Application.Features.Customers.GetById;
using SharedKernel;

namespace Customer.API.Endpoints.Customers;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("users/{userId}", async (
                int userId,
                IQueryHandler<GetUserByIdQuery, UserResponse> handler,
                CancellationToken cancellationToken) =>
            {
                var query = new GetUserByIdQuery(userId);

                Result<UserResponse> result = await handler.Handle(query, cancellationToken);

                return result;
            })
            .WithTags(Tags.Users);
    }
}