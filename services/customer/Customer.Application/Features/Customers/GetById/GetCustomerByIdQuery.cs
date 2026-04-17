using Customer.Application.Abstractions.Messaging;

namespace Customer.Application.Features.Customers.GetById;

public sealed record GetUserByIdQuery(int UserId) : IQuery<UserResponse>;
