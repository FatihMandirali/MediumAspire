using Customer.Application.Abstractions.Messaging;

namespace Customer.Application.Features.Customers.AddCustomer;

public sealed record AddCustomerCommand(string FirstName, string Email, string LastName) : ICommand<string>;