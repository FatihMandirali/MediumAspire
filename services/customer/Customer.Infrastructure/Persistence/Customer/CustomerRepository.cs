using Customer.Application.Abstractions.Persistances.Customer;
using Customer.Application.Features.Customers.AddCustomer;

namespace Customer.Infrastructure.Persistence.Customer;

public sealed class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    public async Task AddCustomer(AddCustomerCommand request)
    {
            var customer = new Domain.Entities.Customer
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                Email = request.Email,
                LastName = request.LastName
            };
    
            await dbContext.Customers.AddAsync(customer);
            await dbContext.SaveChangesAsync();
    }
}