using Customer.Application.Abstractions.Messaging;
using Customer.Application.Abstractions.Persistances.Customer;
using SharedKernel;

namespace Customer.Application.Features.Customers.AddCustomer;

public sealed class AddCustomerCommandHandler(ICustomerRepository customerRepository) : ICommandHandler<AddCustomerCommand, string>
{
    public async Task<Result<string>> Handle(AddCustomerCommand command, CancellationToken cancellationToken)
    {
        await customerRepository.AddCustomer(command);
        return string.Empty;
    }
}