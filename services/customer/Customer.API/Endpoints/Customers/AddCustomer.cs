using Customer.Application.Abstractions.Messaging;
using Customer.Application.DTOs.Customer.Request;
using Customer.Application.Features.Customers.AddCustomer;
using SharedKernel;

namespace Customer.API.Endpoints.Customers;

public sealed class AddCustomer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customer", async (
                CustomerRequest request,
                ICommandHandler<AddCustomerCommand, string> handler,
                CancellationToken cancellationToken) =>
            {
                var query = new AddCustomerCommand(request.FirstName, request.Email ,request.LastName);

                Result<string> result = await handler.Handle(query, cancellationToken);

                return result;
            })
            .WithTags(Tags.Users);
    }
}