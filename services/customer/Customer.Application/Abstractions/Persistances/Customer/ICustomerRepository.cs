using Customer.Application.Features.Customers.AddCustomer;

namespace Customer.Application.Abstractions.Persistances.Customer;

public interface ICustomerRepository
{
    Task AddCustomer(AddCustomerCommand request);
}